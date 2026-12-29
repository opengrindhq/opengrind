## Pattern

A sliding window that counts the prizes from each start, plus a running best of those counts for the window on the left.

## Key insight

Two overlapping windows can always be slid apart without losing a prize. So fix the later window, and add the best window that ends before it starts.

## Questions that lead there

1. Show `question`. How many positions does one window cover? What happens to a prize that is inside both windows?
2. Slide a window right until it starts at its first prize. Can it lose anything? So which starts are worth trying?
3. How would you find the best pair with no cleverness? Show `every-pair`, then step through it. Why do we take some prizes away?
4. How many pairs is that for 100,000 different positions?
5. Two windows overlap. What does the later one add that the first doesn't already cover? Show `slide-apart` one stage at a time.
6. So which pairs can we leave out for good? What happens to the sum when two windows share nothing?
7. How do you count the prizes from every start without counting again each time? Show `count-window`, then step through it. Does r ever move left?
8. Fix the later window. What do you need to know about all the windows before it? Show `record`, then step through it.
9. The later window starts at position 10 and `k` is 2. Where is the last place its partner may start?
10. Show `pair-up`, then step through it. Why does one look at the record stand in for every earlier window?

## Traps

- **Adding the two best single windows.** They may share prizes. Ask: "Is any prize in both?" Let them run `overlap-trap`.
- **Letting the partner end where the later window starts.** Both ends count, so the prize there is won twice. Let them run `example-3`.
- **Pairing with the nearest window instead of the best one.** Ask: "Could an earlier start win more?" Let them run `best-inside`.
- **Reading the record when no partner fits.** In Python, index -1 reads the last box. Let them run `lone-prize`.
- **Leaving out the window's last position.** A window with k equal to 0 still covers one position. Let them run `spaced-zeros`.

## Prerequisites

- Arrays, and a window with two ends that only move forward.
- Binary search for the first value that is at least some limit.
