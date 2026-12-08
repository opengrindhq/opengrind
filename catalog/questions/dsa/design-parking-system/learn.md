## Pattern

Track a count of available things per category, and answer each request with one check and one update.

## Key insight

Cars of different sizes do not compete. The answer for a car depends only on how many spaces of its own size are still free, so one number per size is the whole state.

## Questions that lead there

1. To answer for one car, what do you need to know? Do you need the other cars?
2. Can a car of one size ever use a space of another size?
3. After a car parks, which number changes, and by how much?
4. If you kept a list of parked cars and searched it on every call, how much work would one call take?
5. How could a single number per size replace that list?

## Traps

- **Taking a larger space.** Ask: "Which spaces may a small car use?" Let them run `small-takes-bigger`.
- **Allowing one car too many.** Ask how many big cars fit in a lot with one big space. Let them run `one-each-full`.
- **Taking a smaller space.** Ask: "Can a big car use a medium space?" Let them run `big-car-no-medium`.

## Prerequisites

- Counting with an array or a few variables.
- Car types start at 1, so an array index is one less than the type.
- Returning a boolean from a method and leaving state alone when it is false.
