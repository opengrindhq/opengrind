## Try every side for every stick

Each stick can go on any of the four sides. Trying every combination, and checking at the end that all four sides are equal, gives the right answer. The total must split into four equal sides first, or the answer is `false` straight away.

With up to 15 sticks there are 4 to the power of 15 combinations, about a billion. That is O(4ⁿ) time and O(n) space, and it is too slow at the limits.

## Build the sides one stick at a time

Here is a better way to see the problem. Lay the sticks on the sides in some order, filling one side before starting the next. A set of sticks can be placed this way if some order of it never overfills the current side. Call such a set reachable.

Two facts make this cheap to track:

- The total length of a reachable set is some number of full sides plus part of the current side. So the part of the current side that is filled is the set's total modulo one side length.
- A set with the same members always ends up in the same state, so each set needs only a yes or no answer.

Name each set by a bitmask over the sticks. Start from the empty set. From any reachable set, add a stick not yet in it, if the current side still has room for that stick. The full set is reachable exactly when a square can be made.

On example 2, `matchsticks = [6, 6, 4, 4, 4]`, the total is 24, so each side is 6. Sticks 6 and 6 each fill a side on their own. The three 4s can only be added one after another: after two of them, the side has 8 in it, which is too much. So no set holding all three 4s can be completed, and the answer is `false`.

There are 2ⁿ sets, and each one tries n sticks: O(2ⁿ × n) time and O(2ⁿ) space. At 15 sticks that is about half a million steps.
