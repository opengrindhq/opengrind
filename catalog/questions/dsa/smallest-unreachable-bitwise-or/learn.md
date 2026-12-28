## Pattern

Think bit by bit, and test only the powers of two, smallest first.

## Key insight

A power of two has a single 1 in binary. Any other element with that 1 brings a second one, so only an element equal to the power can make it. Every other number is the OR of smaller powers, so it needs no test. The first power missing from the list is the answer.

## Questions that lead there

1. Show `question`. When does the OR have a 1 in a column? Can adding an element to the group ever remove one?
2. Take the target 6. Which elements must stay out of its group, and why?
3. If you OR every element that fits, what does the result tell you about the target?
4. Show `each-target`, then step through it. Which targets have only one element that fits?
5. What do 1, 2 and 4 look like in binary? Why can't the 12 help to make 8?
6. How slow is this if the answer is about a billion?
7. Suppose 1, 2 and 4 are all in the list. Which numbers can you make without looking at anything else?
8. So which targets are worth testing? Show `powers`, then step through it.
9. Why is every number below the first missing power sure to be made?
10. How many powers can you look up before one must be missing, if elements are at most 10^9?
11. What goes wrong if you return the first number that is not in the list? Show `missing-value`, then step through it.

## Traps

- **Returning the first number not in the list.** Ask whether 1 and 2 can make 3. Let them run `trap-missing-three`, then show the picture of that idea.
- **Counting any element that has the bit.** The element 3 has the 1 that 2 needs, but it brings another. Let them run `example-3`: the answer is 2.
- **Stopping at the largest element.** Ask whether the answer can be larger than every element. Let them run `example-1`: the largest element is 4, and the answer is 8.
- **Adding instead of OR.** With sums, two 1s make a 2. With OR they still make 1. Let them run `example-4`: adding gives 11, not 8.

## Prerequisites

- Binary digits, and what the OR of two numbers gives.
- Powers of two, and why each has a single 1 in binary.
- Looking a value up in a hash set.
