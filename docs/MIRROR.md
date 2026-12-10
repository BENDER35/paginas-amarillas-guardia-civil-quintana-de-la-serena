# Espejo bidireccional GitHub ⇄ GitLab

Repositorios (mismo nombre en ambas plataformas):

- GitHub: https://github.com/BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena
- GitLab: https://gitlab.com/BENDER_5000/paginas-amarillas-guardia-civil-quintana-de-la-serena

## Qué se montó

| Dirección | Mecanismo | Dónde vive la configuración |
|---|---|---|
| **GitHub → GitLab** | GitHub Actions empuja ramas y etiquetas al instante (push) | [`.github/workflows/mirror-a-gitlab.yml`](../.github/workflows/mirror-a-gitlab.yml) |
| **GitLab → GitHub** | 1) Trabajo de GitLab CI *mirror-a-github* 2) **Sondeo cada 10 min** desde GitHub Actions (respaldo si GitLab CI no tiene cuota: fetch al repo público + push a GitHub, sin consumir cuota de GitLab) | [`.gitlab-ci.yml`](../.gitlab-ci.yml) y [`.github/workflows/mirror-desde-gitlab.yml`](../.github/workflows/mirror-desde-gitlab.yml) |

GitLab solo permite **un** pull-mirror por proyecto y no hace
«pull + push» bidireccional nativo en el plan gratuito: por eso ambas
direcciones se implementan con CI. El resultado práctico es el mismo: un
commit en un lado aparece automáticamente en el otro (en GitLab→GitHub,
como máximo en ~10 minutos por el sondeo, o al instante si GitLab CI tiene cuota).

## Por qué no entra en bucle

Un commit se espeja de una dirección a la otra **una sola vez**. Cuando el
destino recibe el commit y su CI lo devuelve, el push responde
`Everything up-to-date` (el destino ya tiene esos SHA): no hay commits
nuevos, no se dispara nada y la cadena termina. No se usan `push --mirror`
ni `--force`: solo se empujan ramas/etiquetas en el sentido rápido (fast-forward).
Los runs concurrentes de espejo están serializados con `concurrency:` en
ambos workflows.

> Regla de convivencia: evita editar *el mismo commit* en ambos lados a
> la vez (historiales divergentes). En caso de divergencia, el push de CI
> fallará ruidosamente (non-fast-forward): resuélvelo a mano con un merge
> en tu clon local y vuelve a empujar a un solo lado.

## Secretos necesarios

| Plataforma | Nombre | Scope mínimo | Cómo se creó |
|---|---|---|---|
| GitHub | `GITLAB_MIRROR_TOKEN` | GitLab: `write_repository` | Token de tu sesión de glab → `gh secret set GITLAB_MIRROR_TOKEN` |
| GitLab | `GH_MIRROR_TOKEN` (variable de CI, enmascarada) | GitHub: `repo` | Token de GitHub (`gh auth token`) → variable de CI del proyecto |

Los tokens **nunca** van en el repositorio: solo en los ajustes secretos de
cada plataforma. Si revocas un token, el trabajo de espejo avisa
(«Falta el secreto…») y se omite sin romper el resto del CI.

## Renovación de los secretos

```bash
# GitHub ← token de tu sesión de glab (funciona como oauth2 para push)
printf %s "$(glab config get token --host gitlab.com)" | gh secret set GITLAB_MIRROR_TOKEN --repo BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena
# GitLab ← token de gh
glab api "projects/<ID_DEL_PROYECTO>"   # (ver el id en la URL del proyecto)
glab api "projects/<ID>/variables" -X POST -f key=GH_MIRROR_TOKEN \
  -f value="$(gh auth token)" -F masked=true -F protected=false
```

## Cómo verificarlo

1. `gh repo view` y la API de GitLab muestran el mismo HEAD
   (`git ls-remote` de ambos repos coincide).
2. Commit de prueba en GitHub → el Action de espejo lo empuja a GitLab en
   segundos/minutos.
3. Commit de prueba en GitLab → el sondeo (`gh workflow run
   mirror-desde-gitlab.yml`) lo empuja a GitHub y el mismo SHA aparece allí.
4. Commit de reversión en un lado para dejar el árbol limpio (también se espeja).

### Resultado de la verificación

PENDIENTE_VERIFICACION

## Si algún día deja de funcionar

1. Mira el trabajo fallido (Actions en GitHub / Pipelines en GitLab).
2. Causa típica nº1: token caducado/revocado → genera uno nuevo y vuelve
   a guardarlo con los comandos de arriba.
3. Causa típica nº2: push non-fast-forward por divergencia → merge local.
4. Comprobación rápida:
   `git ls-remote https://github.com/BENDER35/paginas-amarillas-guardia-civil-quintana-de-la-serena.git refs/heads/main`
   debe dar el mismo SHA que en GitLab.
