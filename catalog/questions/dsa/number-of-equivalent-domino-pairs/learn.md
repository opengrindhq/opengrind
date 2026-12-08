## Pattern

Counting matches by a key. Give each item a key that is the same for everything that should match, then count how many items share each key.

## Key insight

Two dominoes match when they hold the same two numbers in either order. If each domino is written with its smaller number first, matching dominoes end up with the same key. A key seen k times before the current domino gives k new pairs with it.

## Questions that lead there

1. How many pairs are there in total for 40,000 dominoes? What does checking each one cost?
2. Two dominoes `[1, 2]` and `[2, 1]` look different on paper. Why do they still match?
3. Is there a way to write both so they compare equal?
4. Once every key is written the same way, how many earlier dominoes match the one you are looking at?
5. Could you keep a count of each key as you go, instead of looking back?

## Traps

- **Ignoring the turn.** Ask: "Does `[2, 1]` match `[1, 2]` on the table?" Let them run `turned-pair`.
- **Only looking next door.** Ask: "Must matching dominoes sit next to each other?" Let them run `neighbours-only`.
- **Nothing matches.** Ask what the answer is when every domino is different. Let them run `all-distinct`.

## Prerequisites

- Lists and loops over them.
- Dictionaries or counting arrays.
- Counting pairs: n items make n × (n − 1) ÷ 2 pairs.
