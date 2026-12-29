## Pattern

A window of fixed length, its values counted, then put in order by a rule that settles ties.

## Key insight

One count of the window and one ordering settle every pick. More copies go first, and on a tie the bigger value goes first, so the kept values are the first `x`.

## Questions that lead there

1. Show `question`. Which values make up the first window, and how many windows are there?
2. In the first window, how many times does each value appear? Which two do we keep?
3. In the second window, 5 and 9 both appear once. Which one do we keep, and which rule says so?
4. With no cleverness, how would you find the values to keep, one after the other? Show `pick-rounds`, then step through it.
5. For the second pick, which counts did we work out again? Had any of them changed?
6. So count once. What order would put every value we keep at the front? Show `count-and-order`, then step through it.
7. In that picture's last window, all three counts tie. What decides?
8. How do you get from the kept values to the sum? Show `every-window`, then step through it.
9. What if the window holds fewer than `x` different values?

## Traps

- **Leaving ties to the order the values came in.** Ask: "Your code met 20 first. Is that why it should be kept?" Let them run `tie-goes-to-bigger`.
- **Giving ties to the smaller value.** Easy to do when only the count is sorted downward. Let them run `pair-repeats`: it returns 2, and the answer is 4.
- **Adding each kept value once.** Ask how many copies of 50 are in the window. Let them run `repeat-pairs`.
- **Always reading x places.** Ask what is in the third place when the window has two different values. Let them run `fewer-than-x`.
- **Keeping the old counts for the next window.** Let them run `falling-windows`: the second sum comes out 16, and the answer is 8.

## Prerequisites

- Counting values with a hash map.
- Sorting by two things: one first, the other only on a tie.
