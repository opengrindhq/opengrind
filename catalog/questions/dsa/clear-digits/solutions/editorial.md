## Find, remove and repeat

Find the leftmost digit. Delete it, and delete the nearest letter still standing to its left. Then search again from the start, since the removal changes what is nearest to the next digit. Stop when no digit is left.

Each round scans the string, and there can be up to 50 digits in 100 characters. That is O(n²) time and O(n) space. It is correct and fast enough at this size, but each round repeats work.

## Stack of standing letters

Read the string from left to right and keep the letters that still stand on a stack. A digit always takes the nearest standing letter to its left, and that letter is the top of the stack, because any letter after it has either been removed already or would be on top of it. So a digit pops the top, and a letter is pushed.

Each character is handled once: O(n) time and O(n) space. The guarantee in the statement means a digit never finds an empty stack.

On `ab1c2d`:

| Character | Stack before | Action | Stack after |
|---|---|---|---|
| a | (empty) | push | a |
| b | a | push | a b |
| 1 | a b | pop b | a |
| c | a | push | a c |
| 2 | a c | pop c | a |
| d | a | push | a d |

The stack ends as `ad`, which is the answer.
