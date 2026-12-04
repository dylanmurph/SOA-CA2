# Tournament Organiser API (SOA CA2)

This is a basic organiser for running any kind of 1v1 tournament. Users can register, log in, create tournaments, and join or withdraw from tournaments. Admins can manage games and all tournaments. Organisers can manage their own tournaments.

**Live API:** https://soa-ca2-dylan-api-dth7g2aqc9dbejfm.norwayeast-01.azurewebsites.net/

## Architecture
- **SOA-CA2.Api** | controllers / services / repositories / database
- **SOA-CA2.Shared** | DTOs / Enums
- **SOA-CA2.Client** | Blazor
- **SOA-CA2.Test** | xUnit + Moq unit tests
- **Tables:** Games, Players, Tournaments, Registrations
- **Auth:** JWT bearer tokens, BCrypt password hashing, Player/Admin roles

## Endpoints (`/api/v1`)
| Method | Route | Auth |
|---|---|---|
| POST | `/auth/register` | - |
| POST | `/auth/login` | - (returns JWT) |
| GET | `/auth/me` | Logged in |
| GET | `/games`, `/games/{id}` | - |
| POST / PUT / DELETE | `/games`, `/games/{id}` | Admin |
| GET | `/tournaments`, `/tournaments/{id}` | – |
| POST | `/tournaments` | Logged in |
| PUT | `/tournaments/{id}` | Organiser or Admin |
| GET | `/tournaments/{tournamentId}/registrations` | – |
| GET | `/registrations/{id}` | – |
| GET | `/registrations/me` | Logged in |
| POST | `/tournaments/{tournamentId}/registrations` | Logged in |
| DELETE | `/registrations/{id}` | Owner or Admin |

## Testing
- **Postman:** `postman/SOA-CA2-postman-collection-v1.json`, set `baseUrl` to the live URL or `https://localhost:7057`.
- **Manual:** `SOA-CA2.Api/SOA-CA2.Api.http`.

## Run locally
1. Set user secrets on SOA-CA2.Api: `ConnectionStrings:DefaultConnection`, `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`.
2. Start SOA-CA2.Api and SOA-CA2.Client (multiple startup projects).