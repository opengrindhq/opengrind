## Pattern

Greedy with counts, inside a short list of guesses: the smallest number limits what `k` can be, and for each `k` the pairs are forced from the smallest number up.

## Key insight

The smallest number left can't be a higher one, because its partner would be smaller still. So it must be lower, and its partner is exactly 2k above it. Used once, this leaves only a few values of k to try. Used again and again, it settles every pair for one k.

## Questions that lead there

1. Show `question`. If a number is lower, how far away is its partner?
2. Take the smallest number. Could it be a higher one? Where would its partner be?
3. So its partner is one of the other numbers. If you guess which, what do you know about k?
4. Show `tries` and step to the first gap. What does a gap of zero say about k? What about an odd gap, later on?
5. How many values of k can there be for 2,000 numbers?
6. Now k is fixed. After the smallest number and its partner are gone, what can you say about the next smallest?
7. Show `pair-up` and step to the 4 on the first line. What does it need? Could another pairing have saved this k?
8. Step on to the second line. Two 3s are left. How many 7s do they need?
9. Step again. Why does the walk pass over 5, 7 and 8?
10. You have a lower number and k. Which number goes into the answer?

## Traps

- **Taking the smaller half as the lower list.** Ask: "Is every lower number smaller than every higher one?" Let them run `trap-halves`.
- **Trusting the first even gap.** Ask: "What if the smallest number's real partner is further away?" Let them run `spread-typical`, where the first gap leaves a number alone.
- **Rounding half of an odd gap.** Ask: "What is k when the gap is 1?" Let them run `small-duplicates`, where rounding makes k zero and every number pairs with itself.
- **Giving one copy two roles.** Ask: "The 5 is the partner of 1. Can it also be a lower number?" Let them run `example-2` without lowering the partner's count.

## Prerequisites

- Counting how often each value occurs, with a hash map.
- Sorting a list of numbers.
- Saying why a greedy step is safe, at least informally.
