## Pattern

Keep a running count for each kind of thing, and answer each request with one check and at most one update.

## Key insight

Cars of different kinds never compete for a space. Whether a car parks depends only on how many spaces of its own kind are free, so one number per kind is all the object has to keep.

## Questions that lead there

1. Show `question`. The first car is a big one. Does it park? What about the two small cars that come next?
2. What must the object remember between calls, so it can answer the next car?
3. Suppose it remembers every parked car. How would you answer a new one? Show `search-parked`, then step through it.
4. How much of the list does each call read, and what happens to that as the lot fills?
5. Which entries of the list could change the answer for a small car? Do you need the entries, or only how many there are?
6. So what is the least you could keep for each kind? Show `free-counts`, then step through it.
7. When a car parks, which number changes, and by how much? What changes when a car is turned away?
8. In that run, the second small car is turned away. Which spaces were free at that moment, and why don't they help?

## Traps

- **Taking a larger space.** Ask: "Which spaces may a small car use?" Let them run `small-takes-bigger`.
- **Allowing one car too many.** Ask how many big cars fit in a lot with one big space, and what the number should say after the first. Let them run `one-each-full`.
- **Taking a smaller space.** Ask: "Can a big car use a medium space?" Let them run `big-car-no-medium`.

## Prerequisites

- A class that keeps values between calls.
- A list of three numbers, read by position.
- Car types start at 1 and list positions at 0, so a type's number is one position earlier.
