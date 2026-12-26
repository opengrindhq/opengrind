## Pattern

A greedy scan of a sorted list that keeps one number: how far the sums go with no value left out.

## Key insight

Say every value from 1 to `reach` can be made. An element that is at most `reach + 1` leaves no value out, and `reach` grows by that element. A bigger one can't help make `reach + 1`, and neither can any later element. So the scan stops, and `reach + 1` is the answer.

## Questions that lead there

1. Show `question`. Can you make 1 from this list? Can you make 2?
2. When we put in one more element, which sums stay, and which are new?
3. How would you find the answer with no cleverness at all? Show `every-sum`, then step through it.
4. How big is that table when the total is a billion?
5. We only want the first value that can't be made. What do we know about every value below it?
6. Say 1 and 2 are in, so 1 to 3 can be made. What does a 3 do? A 4? A 5? Show `one-more`, one row at a time.
7. So which elements are safe to take, and how far does `reach` go after each?
8. When the next element is too big, can a later one still make `reach + 1`? Why not?
9. Show `walk`, then step through it. Before each step, ask whether the element is taken.
10. What is the answer when every element is taken?
11. Someone says each element makes exactly one more value. Show `by-place`, then step through it. Where does it go wrong?

## Traps

- **Counting elements.** Ask: "How many new values does the 3 make in 1, 2, 3, 20?" Let them run `index-trap`.
- **Answering with the total plus one.** Ask: "Can every value up to the total be made?" Let them run `gap-trap`.
- **Looking for the smallest value not in the list.** Ask: "Can a value that is not in the list still be made?" Let them run `smallest-missing-trap`.
- **Refusing an element equal to `reach + 1`.** Ask: "Nothing is made yet and the first element is 1. Do you take it?" Let them run `single-one`.

## Prerequisites

- Arrays and a single pass over them.
- Sums of some of the elements of a list, each used at most once.
- Saying why a greedy step is safe, at least informally.
