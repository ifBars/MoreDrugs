# Changelog

## Unreleased

- Price MDMA mixes with the native product-value calculation, so each mixer's
  effects change the price instead of a flat $10 increase. An unmixed tablet
  stays at $190. Requires S1API 3.2.4.
- Known issue: on IL2CPP, mixed MDMA products and their recipes are lost on reload until
  an S1API release includes ifBars/S1API#435.

## 1.0.3 - 2026-10-12

- Update MDMA precursor trash registration for Schedule I 0.4.7f12.
- Adapt Disco Davey's jacket, sneakers, and sling bag to the new native avatar
  object and attachment system while keeping released content and supplier IDs.
- Use S1API's custom placement-ghost builder for the manual tablet press.
- Require matching S1API 3.2.1 builds and fresh IL2CPP game wrappers.

## 0.1.0 - Unreleased

- Add the reusable custom-drug module foundation.
- Add MDMA as the first product kind.
- Add embedded GLB presentation, native-shell baggie and jar contents, generated
  icons, save reconstruction, Product Manager metadata, and Chemistry Station
  production.

