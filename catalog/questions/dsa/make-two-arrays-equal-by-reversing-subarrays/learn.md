## Pattern

Work out what the allowed moves can reach, then compare the one thing they can never change. Here that is how many times each value appears.

## Key insight

Reversing the run that ends on a wanted value brings that value to the front of the run. So reversals can reach every order of `arr`. They never add, remove or change an item, so only the count of each value decides the answer.

## Questions that lead there

1. Show `question`. After one reversal, what is different about arr, and what is still the same?
2. Reverse a run. Where does its last item end up?
3. Target wants a certain value at position 0. Which run would you reverse to bring it there?
4. How would you fix position 1 next without spoiling position 0? Show `build`, then step through it.
5. When could this walk get stuck? Show `build-stuck`, then step through it. Could any other moves have helped?
6. So which orders of arr can you reach? What is left to compare?
7. What could you do to both arrays so that order stops mattering? Show `in-order`, then step through it.
8. What does sorting cost, and what does it work out that you don't need?
9. How could you track how many of each value there are in one pass over each array? Show `balance`, then step through it.
10. What does a count above zero say, and one below zero? Show `balance-off`, then step through it.

## Traps

- **Comparing only which values appear.** Ask whether two arrays with the same different values must have as many of each. Let them run `count-trap`.
- **Stopping after one reversal.** Ask what they could still do after the first move. Let them run `needs-two-moves`.
- **Comparing the totals.** Ask whether two different sets of numbers can add up to the same total. Let them run `same-sum-differs`.
- **Searching from the front again.** When building target, ask which items are already placed and must be left alone. Let them run `count-trap`.

## Prerequisites

- Arrays, and reversing part of one.
- Sorting a list.
- A hash map used to count how often each value appears.
