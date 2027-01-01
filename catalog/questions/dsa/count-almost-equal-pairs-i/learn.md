## Pattern

Do the work for each item once and store it, then answer every pair with a lookup.

## Key insight

What one swap can make from a number doesn't depend on its partner. So give each number one list of its results, with the number itself on it. A pair counts when either number is on the other's list.

## Questions that lead there

1. Show `question`. Which pairs are almost equal, and which swap shows it?
2. How many ways are there to swap two digits of a 3-digit number? Of a 7-digit number?
3. So how could you test one pair with no cleverness at all?
4. Can one swap turn 31 into 130? Can one swap turn 130 into 31? What does that say about which number to swap?
5. Show `every-pair`, then step through it. Which numbers keep coming back in the bottom rows?
6. Does the list of results from 130 change when its partner changes? What could you do with that?
7. Equal numbers need no swap. What should each list start with, so they are found too?
8. Show `make-lists`, then step through it. What happens to a result that starts with a zero?
9. With the lists made, what is left to do for one pair? Show `look-up`, then step through it.
10. In which structure should each list be kept, so that looking for one value is quick?

## Traps

- **Swapping only in the earlier number.** Ask: "Can 6 become 60? Can 60 become 6?" Let them run `swap-on-later-side`.
- **Treating the same digits as enough.** Ask how many swaps turn 1234 into 2143. Let them run `anagram-two-swaps`.
- **Asking whether the two lists share any value.** That allows a swap in each number, which is two swaps. `anagram-two-swaps` catches this one too.
- **Leaving the number itself off its list.** Ask what swaps a one-digit number has. Let them run `example-2`.
- **Keeping the results as text.** Ask whether `03` and `3` match as text. Let them run `two-numbers-zero`.

## Prerequisites

- Two nested loops that visit every pair once.
- Turning a number into its digits and back.
- A hash set, and why looking in it is quick.
