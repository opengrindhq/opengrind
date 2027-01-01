## Pattern

Greedy matching inside one sorted list: the lower half are the small values, the upper half are the partners, and two positions move forward through them.

## Key insight

There are at most half as many pairs as values, so the small values can all come from the lower half and the partners from the upper half. Take partners from the smallest up. One that is too small for the smallest waiting value is too small for all of them. One that is large enough should be used right away, since later partners are at least as large.

## Questions that lead there

1. Show `question`. Which values could be the partner of the 5? Which could be the partner of the 2?
2. What if the smallest value always takes the largest? Show `ends-first`, then step through it. Which value did the 2 really need?
3. If you had to make exactly three pairs, which three values would you choose as the small ones? Which three as partners?
4. How would you line those two groups up? Show `one-more-pair`, then step through it.
5. Why does a failed line-up mean that no other choice works?
6. How much work is that for 100,000 values, if every number of pairs up to half is tested?
7. How many small values can there be at most? So which part of the sorted list can they come from?
8. Take the smallest partner. If it is too small for the smallest waiting value, can it suit any other?
9. If it is large enough, why is it safe to use it now? Show `walk`, then step through it.
10. In the last step, why does the 7 stay unmarked?

## Traps

- **Pairing the smallest with the largest.** Ask: "Who needed that largest value more?" Let them run `outside-in-trap`.
- **Giving each value its closest partner.** Ask: "Could that partner have been a small value itself?" Let them run `outside-in-trap`, where 1 takes the 2 and the 3 is left alone.
- **Asking for a strictly larger partner.** Ask: "Is exactly twice enough?" Let them run `two-just-fit`.
- **Letting the small position pass the middle.** Ask what is left to pair when every small value has a partner. Let them run `odd-count`, where the last partner has nobody waiting.
- **Returning pairs instead of indices.** Ask how many indices one pair marks. Let them run `two-just-fit`.

## Prerequisites

- Sorting a list of numbers.
- Moving two positions through a sorted list in a single pass.
- Saying why a greedy choice is safe, at least informally.
