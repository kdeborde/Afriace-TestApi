# Afriace Sample API

A throwaway **mock target** for exercising an API client tool. It exposes every HTTP method, a
range of request body/content types, the three common auth schemes, an OpenAPI document you can
import, and a GraphQL endpoint. Data is in-memory and resets on restart.

Built with ASP.NET Core Minimal API (.NET 10), built-in OpenAPI, [Scalar](https://scalar.com) UI,
and [HotChocolate](https://chillicream.com/docs/hotchocolate) for GraphQL.

## Run

```bash
dotnet run
```

Default URLs (see `Properties/launchSettings.json`):

| What | URL |
|------|-----|
| Scalar API reference UI | <http://localhost:5023/scalar> |
| OpenAPI document (import this) | <http://localhost:5023/openapi/v1.json> |
| GraphQL endpoint + Nitro IDE | <http://localhost:5023/graphql> |

`dotnet run --launch-profile https` also serves HTTPS on `https://localhost:7212`.
You can override the port: `dotnet run --urls http://localhost:5099`.

## REST endpoints

### Products — every HTTP verb (`/api/products`)
| Method | Path | Notes |
|--------|------|-------|
| GET | `/api/products` | list |
| GET | `/api/products/{id}` | one (404 if missing) |
| POST | `/api/products` | create → 201 + `Location` |
| PUT | `/api/products/{id}` | full replace |
| PATCH | `/api/products/{id}` | partial update (omitted fields unchanged) |
| DELETE | `/api/products/{id}` | 204 |
| HEAD | `/api/products/{id}` | existence check, no body |
| OPTIONS | `/api/products` | `Allow` header lists methods |

### Body / content types (`/api/body`)
`POST /api/body/json`, `/form`, `/upload` (multipart file), `/text`, `/xml`, `/binary`.

### Utility helpers (httpbin-style)
`ANY /echo` (reflects the request), `GET /status/{code}`, `GET /headers`, `GET /delay/{seconds}` (max 10).

### Auth (`/api/secure`)
`POST /auth/token` issues a JWT. Protected routes: `/api/secure/bearer`, `/api/secure/apikey`,
`/api/secure/basic`. Sample credentials live in `appsettings.json`:

- Basic / token login: `demo` / `password`
- API key header: `x-api-key: sample-api-key-12345`

## Sample requests

```bash
B=http://localhost:5023

# CRUD
curl $B/api/products
curl -X POST $B/api/products -H 'Content-Type: application/json' \
  -d '{"name":"Shea Butter","category":"Beauty","price":9.99,"inStock":true,"tags":["natural"]}'
curl -X PATCH $B/api/products/1 -H 'Content-Type: application/json' -d '{"price":13.75}'
curl -I $B/api/products/1                 # HEAD
curl -i -X OPTIONS $B/api/products         # Allow header

# Body types
curl -X POST $B/api/body/form -d 'name=Drum&category=Music&price=120'
curl -X POST $B/api/body/upload -F file=@./README.md -F note=demo
curl -X POST $B/api/body/text -H 'Content-Type: text/plain' --data-binary 'raw text'
curl -X POST $B/api/body/xml  -H 'Content-Type: application/xml' \
  --data-binary '<Product><Name>X</Name><Category>C</Category><Price>5</Price><InStock>true</InStock></Product>'
curl -X POST $B/api/body/binary -H 'Content-Type: application/octet-stream' --data-binary @./README.md

# Utility
curl $B/status/418
curl $B/delay/2

# Auth
TOKEN=$(curl -s -X POST $B/auth/token -H 'Content-Type: application/json' \
  -d '{"username":"demo","password":"password"}' | python3 -c 'import sys,json;print(json.load(sys.stdin)["access_token"])')
curl -H "Authorization: Bearer $TOKEN" $B/api/secure/bearer
curl -H 'x-api-key: sample-api-key-12345' $B/api/secure/apikey
curl -u demo:password $B/api/secure/basic
```

### GraphQL

```bash
curl -X POST $B/graphql -H 'Content-Type: application/json' \
  -d '{"query":"{ products { id name price inStock } }"}'

curl -X POST $B/graphql -H 'Content-Type: application/json' \
  -d '{"query":"mutation { addProduct(input:{name:\"GQL\",category:\"C\",price:3,inStock:true,tags:[]}) { id name } }"}'
```

Open `/graphql` in a browser for the interactive Nitro IDE (schema explorer + query editor).
```graphql
query        { products { id name price } }
query        { product(id: 1) { name category } }
mutation     { updateProduct(id: 1, input: { name: "New", category: "C", price: 1, inStock: true, tags: [] }) { id name } }
mutation     { deleteProduct(id: 3) }
```
