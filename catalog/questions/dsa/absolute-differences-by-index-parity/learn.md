## Pattern

One walk over the list, with a separate running value for the even positions and for the odd positions.

## Key insight

An element changes only its own group's running value. So the two groups can take turns in one walk, and neither has to be copied out.

## Questions that lead there

1. Show `question`. Cover the orange elements. What result does the blue group give?
2. Now do the orange group. Did you need any blue element for it?
3. What is the simplest program that does what you just did by hand? How much does it copy?
4. Read the list from left to right instead. When you reach position 2, what do you need to remember from before?
5. And at position 4? Is the element at position 2 enough, or do you need something made from positions 0 and 2?
6. What do you need for the odd positions? So how many numbers do you keep in all?
7. How does the program know which group position `i` belongs to? Show `one-walk`, then step through it. Before each step, ask which row gets the next value.
8. What is the odd result when the list has one element?
9. What happens if you subtract and leave out the absolute value? Show `keep-the-sign`, then step through it.
10. Is one walk faster than copying the groups out? What does it save?

## Traps

- **Leaving out the absolute value.** Ask: "What is 2 minus 5, and how far apart are they?" Let them run `signed-trap`.
- **Taking the absolute value only at the end.** Ask: "The value was -3 before the last step. What should it have been?" Let them run `signed-trap` again.
- **Comparing with the group's previous element.** Ask: "Is that the running value, or the element before?" Let them run `example-3`.
- **Comparing with the neighbour in the list.** Ask: "Which group is that neighbour in?" Let them run `example-1`.
- **Expecting both groups to have elements.** Let them run `example-2`, where the odd group is empty.

## Prerequisites

- Reading a list once with its positions.
- The remainder on dividing by 2, to tell even from odd.
- The absolute difference of two numbers: how far apart they are.
