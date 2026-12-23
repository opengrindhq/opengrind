## Pattern

Exclusive-or: pairs cancel, and one bit of what is left splits the list into two groups with one single in each.

## Key insight

Folding every value together cancels the pairs and leaves the two singles mixed. Each one in that total marks a bit where they differ. Split the list on one such bit: the singles part, and each pair stays together and cancels.

## Questions that lead there

1. Show `question`. When you meet a value, can you tell whether its twin is still to come?
2. What if equal values sat side by side? Show `sorted-walk`, then step through it. How far may `i` move after a single?
3. Can you skip the sort by counting? Show `value-counts`, then step through it. How big does the map get, and what does the question allow?
4. Meeting a value the second time should undo the first. Which operation on bits does that?
5. Show `cancel-pairs`, then step through it. Every pair is gone, so what is `total` made of?
6. Look at one bit of `total` that is a one. What does it say about the two singles?
7. Split the list on that bit. Where do the two singles go? Can the two copies of a pair ever end up in different groups?
8. Show `split-groups`, then step through it. What is `first` at the end, and how do you get the other single without a third pass?

## Traps

- **Splitting on the last bit.** Ask whether the two singles must differ there. Let them run `trap-same-parity`, where both are even.
- **Both answers odd.** Ask what a split into odd and even returns now. Let them run `trap-both-odd`.
- **Moving two boxes after a single in the sorted walk.** Ask what happens to the next pair. Let them run `adjacent-singles`.
- **Negating the total.** Ask what happens in C++ when it is the smallest 32-bit integer. Let them run `total-is-smallest-int`.

## Prerequisites

- Binary numbers, and what `&` and `^` do to a single bit.
- Finding the one value with no twin by folding a whole list together.
