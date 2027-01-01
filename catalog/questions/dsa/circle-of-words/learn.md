## Pattern

Turn each word into an arrow from its first letter to its last. Then check the letters instead of searching for an order.

## Key insight

A circle exists exactly when every letter starts as many words as it ends, and the words tie all their letters into one group.

## Questions that lead there

1. Show `question`. Which letters of a word decide what can stand next to it?
2. How would you look for a circle with no cleverness at all? Show `every-order`, then step through it.
3. Why is it enough to try one first word? What goes wrong right after `arc`?
4. How many orders could there be for a long list? Do we need the order, or only yes or no?
5. In a circle, what has to happen each time a word arrives at a letter? Show `count-ends`, then step through it.
6. What do the counts say about `ab`, `bc`, `cd`? Show `unequal`.
7. Can every count be equal and still leave no circle? Let them look for one before you show anything.
8. How could we tell that all the words hang together? Show `join`, then step through it.
9. Now show `two-groups`. Which of the two checks catches it?
10. Are the two checks enough? Show `stitch` one stage at a time. Where can a walk get stuck, and what do we do with the words left over?

## Traps

- **Checking only the counts.** Ask: "Could these words split into two groups that never meet?" Let them run `disconnected-pair`.
- **Checking only the group.** Ask: "After the last word, is there always a word to go to?" Let them run `loop-plus-spur`.
- **Asking only whether each letter has some start and some end.** The two numbers must be equal. Let them run `unbalanced-chain`.
- **Counting unused letters as groups.** A letter no word starts or ends with is not part of the circle. Let them run `example-1`.
- **Taking the first word that fits and never undoing.** Ask what is left over after the first two words. Let them run `example-4`.

## Prerequisites

- Counting with a small array, one place for each letter.
- Graphs with directed edges.
- Joining groups with union-find. A depth-first search works too.
