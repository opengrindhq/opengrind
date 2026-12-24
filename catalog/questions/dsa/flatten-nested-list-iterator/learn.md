## Pattern

A depth-first walk that pauses between calls, with a stack that keeps its place.

## Key insight

To carry on after a pause, we only need the lists we are inside and how far we are in each. The list entered last finishes first, so they go on a stack.

## Questions that lead there

1. Show `question`. In what order do the integers come out? What happens at the empty list?
2. What is the simplest iterator that gives the right answers? Show `every-call`, then step through it.
3. What does each call throw away? What could we do once instead?
4. Show `copy-once`, then step through it. What if the caller wants only the first integer?
5. So let's walk only as far as asked. We returned 4 and paused. What must we remember? Show `place`, and step on once they have named the two lists.
6. Which of those lists will finish first? What does that suggest for keeping them?
7. `has_next` looks at the top list. What three things can it find, and what should it do for each?
8. Show `open-lists`, and step to where 9 is returned. Which lists are finished now, and where does the walk go next?
9. Step through the rest. What did the empty list need that the others didn't?
10. What if `has_next` answered false at the empty list? Show `empty-is-not-the-end`, then step through it.
11. What is the most the stack ever holds?

## Traps

- **Stopping at an empty list.** Ask what is left in the list around it. Show the last picture, the one that stops at an empty list. Let them run `trap-empty-middle`.
- **Answering true for any list.** Ask what the call after it would return for `[[], [[]]]`. Let them run `example-2`.
- **Moving on when has_next is asked.** Ask what happens if `has_next` is called twice in a row. Let them run `repeat-has-next`.
- **Stepping in without counting the list as passed.** Ask where the walk goes when that list ends. Let them run `example-1`.
- **Going only one list deep.** Ask how deep an integer can be. Let them run `trap-two-deep`.

## Prerequisites

- A function that calls itself, to walk a list inside a list.
- A stack: the last item added comes off first.
