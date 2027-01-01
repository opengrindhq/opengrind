## Pattern

Counting by choices: pick which positions copy the value before them, then multiply the choices for the values. The picking is a binomial coefficient, worked out with factorials and a modular inverse.

## Key insight

Fix which positions copy, and every such shape can be filled in the same number of ways. So the answer is the number of shapes times the ways to fill one.

## Questions that lead there

1. Show `question`. In an array of `n` values, how many neighbouring pairs are there?
2. Walk along one array that counts. After the first value, what two things can each position do?
3. Say positions 2 and 3 copy and position 4 changes. How many values can each of the four positions take?
4. Now pick other positions to copy. Does the product change? Show `shapes`, then step through it.
5. So what is the only thing left to count?
6. Look at the newest position. If it changes, where are the copies? If it copies, how many are left for the others? Show `rows`, then step through it.
7. How many additions is that when `n` is 100,000 and `k` is 50,000?
8. Line up all the positions and let the first `k` copy. Which line-ups give the same shape? Show `line-up`, and step to where the repeats are counted.
9. We only keep remainders. Why can't we divide one by another, and what could we multiply by? Step through the rest of `line-up`.

Growing the array one value at a time, and keeping a count for each number of equal pairs, is also correct. It costs O(n × k), the same as `rows`. Accept it, then ask what every shape has in common.

## Traps

- **Leaving out the first value.** It has no value before it, so it takes all `m` values. Ask how many values position 1 can take. Let them run `all-changes`, which gives 32 in place of 96.
- **Giving a change all `m` values.** Then a position that should change can still copy. Ask what the value before it rules out. Let them run `example-1`.
- **Choosing from `n` positions.** The first one can't copy. Ask how many pairs an array of `n` values has. Let them run `example-1`.
- **Dividing remainders with integer division.** Small inputs hide it, because nothing has passed the modulus yet. Let them run `random-large`.

## Prerequisites

- Multiplying independent choices.
- Factorials, and the number of ways to choose `k` things out of a group.
- Remainders: adding and multiplying them.
- Raising a number to a power by repeated squaring.
