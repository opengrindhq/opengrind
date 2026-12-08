## Rescan until nothing cancels

Scan the string from left to right and drop every neighbouring equal pair you meet. Then scan again, since a cancel can make two new letters neighbours. Stop when a whole scan cancels nothing.

Every scan is legal, so the answer is right. But one scan can undo only the innermost cancel of a nested string. A string that reads as a run of letters followed by its mirror image cancels one level per scan, so there can be about n / 2 scans. That is O(n²) time, with O(n) space for each scan's output.

## Keep a stack of kept letters

Read the letters in order. Keep the ones that are not cancelled yet on a stack. For each new letter, look at the top of the stack. If it matches, pop it, since the pair is cancelled. If not, push the new letter.

This works because a cancel only joins the letter below the pair with the letter after it. The letter below is the new top, so it is the one to check next. Nothing deeper in the stack can change.

On the first example, `abccbd`:

| Read | Stack before | Action | Stack after |
|---|---|---|---|
| a | (empty) | push | a |
| b | a | push | a b |
| c | a b | push | a b c |
| c | a b c | matches top, pop | a b |
| b | a b | matches top, pop | a |
| d | a | push | a d |

The answer is `ad`. Each letter is pushed and popped at most once, so the stack takes O(n) time and O(n) space.
