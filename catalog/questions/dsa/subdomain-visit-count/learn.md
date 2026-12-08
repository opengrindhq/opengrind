## Pattern

Totals for many keys, where one input item feeds several keys at once.

## Key insight

Each record adds its count to every trailing name of its domain. A map keyed by name keeps one running total per name, however many records share it.

## Questions that lead there

- For one record, how many names does it add to?
- When a name shows up in a second record, what should happen to its total?

## Traps

- Replacing a name's total with the latest count instead of adding to it: `two-tops` and `same-domain-twice`.
- Mixing up two names that look alike, one a part of the other's domain: `look-alike-names`.

## Prerequisites

Splitting strings at a character, and dictionaries or maps from key to total.
