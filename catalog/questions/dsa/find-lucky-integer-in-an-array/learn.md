## Pattern

Finding the values that match a rule about how many copies they have: count everything in one pass, then compare each value once.

## Key insight

The rule compares a value with its own count, and nothing else. A value's count is the same whichever copy you start from, so each count only has to be found once. After that, one comparison settles each value.

## Questions that lead there

1. Show `question`. What do you need to know about the value 4 to say whether it is lucky?
2. How would you find that with no cleverness at all? Show `count-again`, then step through it.
3. Which rows of the grid told you something new, and which repeated an earlier row?
4. What could you keep, so that meeting a value again costs one addition and not a whole read?
5. Show `count-once`, then step through it. When 4 has its fourth copy, why can't we call it lucky yet?
6. Once the array has ended, what do you compare for each value? Show `compare`, then step through it.
7. Both 4 and 1 are lucky. Which one is the answer, and does the order you compare them in matter?
8. What if the rule were "at least as many copies"? Show `one-too-many`, then step through it.
9. What should the code return when nothing is lucky, and where does that come from?

## Traps

- **Calling any repeated value lucky.** Ask: "Is 3 lucky when the array holds four 3s?" Let them run `repeated-trap`.
- **Returning the first lucky value.** Ask: "Is the first lucky value always the largest?" Let them run `first-lucky-trap`.
- **Accepting at least as many copies.** Ask: "Do five copies of 4 make 4 lucky?" Let them run `over-count-trap`.
- **Starting the best value at 0.** Ask: "What do you return when nothing is lucky?" Let them run `example-3`.

## Prerequisites

- A single pass over an array.
- Reading and changing a count in a hash map, a table that finds an entry by its key.
- Keeping the largest value seen, starting from one that any real value beats.
