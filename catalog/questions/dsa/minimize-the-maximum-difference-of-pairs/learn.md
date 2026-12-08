## Pattern

Guess an answer, then check the guess with a quick greedy pass. The answer is a single number, and a larger guess is never harder to satisfy.

## Key insight

If every pair may have a gap up to some limit, then any larger limit works too. For one limit, sorting the values and pairing neighbours that fit gives the most pairs possible. So you only need the smallest limit where that count reaches `p`.

## Questions that lead there

1. What should the answer be when no pairs are needed?
2. For one pair, which two values should you pick? Does their order in the list matter?
3. If you fix the widest gap you can accept, how would you count the pairs that fit under it?
4. Once the values are sorted, which pairs are worth considering?
5. If one limit works, does a bigger limit work too?
6. How could you find the smallest working limit without trying every number?

## Traps

- **Pairing by position.** Ask: "Does the widest gap change if you sort the values first?" Let them run `unsorted-chain`.
- **Looking only at the smallest values.** Ask: "Must the one pair come from the smallest values?" Let them run `far-first-trap`.
- **Using one value twice.** Ask: "Can a value sit in two pairs at once?" Let them run `overlap-trap`.
- **The empty case.** Ask: "What should the answer be when no pairs are needed?" Let them run `no-pairs-large`.

## Prerequisites

- Sorting a list and walking through it once.
- Saying why a greedy choice is safe, at least informally.
