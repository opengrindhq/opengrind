## Pattern

Draw from a smaller range, then replace the draws that hit a blacklisted value with a free value from outside the range.

## Key insight

The number of blacklisted values inside the smaller range equals the number of free values outside it. Pairing them up once, at construction, makes each pick a single draw and a lookup, and keeps every free value equally likely.

## Questions that lead there

1. If the blacklist is tiny, what is the simplest way to pick? When does that plan slow down?
2. How many free values are there? If you could draw from exactly that many values, what would you need?
3. Which blacklisted values fall inside the smaller range? Which free values lie outside it?
4. Can you match the two lists one to one? Why does each free value get used once?
5. When should the matching be built, and what does each pick then cost?

## Traps

- **Replacing with a blacklisted value.** Let them run `remap-trap`.
- **Falling back to a fixed value.** Let them run `fallback-trap`.
- **Drawing from a range one value short.** A free value then never comes back. Let them run `remap-trap`.

## Prerequisites

- Uniform random integers in a range.
- Hash sets and maps for constant-time membership and lookup.
