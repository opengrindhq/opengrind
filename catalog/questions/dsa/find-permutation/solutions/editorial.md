## Insert each number at the front

Read the pattern from left to right, and keep the numbers that are still waiting in a list. Each new number goes to the front of that list, because a fall means the next number is smaller, so the waiting numbers must come out from the top down. When the pattern rises, or when it ends, write the whole waiting list into the answer and start a new one.

This is correct. But inserting at the front of a list moves every number already in it. A pattern of 100,000 falls makes one list of 100,000 numbers and shifts it every time. That is O(n^2) in the worst case. O(n) space.

## Hold numbers on a stack

Use a stack in place of the front-inserted list. Push each number as you read it. A stack already gives you the newest number first, so when a rise or the end comes along, pop everything off into the answer.

Why this is the smallest order: a number can only be written once the next move is a rise. Until then, the smaller number has to come after it, so it waits. Writing the waiting run from the top down puts the smallest available number first at each point.

On the first example, `s = "IDID"`:

| Step | Read | Stack after push | Rise or end? | Answer so far |
|---|---|---|---|---|
| 1 | `I` | `1` | yes, pop | `1` |
| 2 | `D` | `2` | no | `1` |
| 3 | `I` | `2 3` | yes, pop `3` then `2` | `1 3 2` |
| 4 | `D` | `4` | no | `1 3 2` |
| 5 | end | `4 5` | yes, pop `5` then `4` | `1 3 2 5 4` |

Each number is pushed once and popped once, so the whole walk is O(n) time and O(n) space.
