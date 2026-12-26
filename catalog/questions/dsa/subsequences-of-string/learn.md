## Pattern

Decide one letter at a time, try both choices, and take the first change back before trying the next.

## Key insight

Each letter is either dropped or kept, whatever was chosen before it. So one function can decide one letter and call itself for the next. Every answer has exactly one path of choices, and the path that keeps nothing is not saved.

## Questions that lead there

1. Show `question`. Why are `o` and `zo` each returned twice?
2. One loop could list the answers of one letter. What would you need for two letters, and for sixteen?
3. Look at just the first letter. What are the two things you could do with it?
4. Once that letter is decided, what is left to decide? Show `choices`, then take its first steps.
5. What does a box in the last column hold? Which one is not saved, and why?
6. Before keeping the first letter, what must be taken back off?
7. Pick any answer. How many paths lead to it?
8. If each letter doubles the paths, how many answers do `n` letters give?
9. Could we put the answers in a set? Show `same-letters`, then step through it.
10. Could we return only side-by-side pieces? Show `gap`, then step through it.

## Traps

- **Using a set.** Ask whether two equal letters sit at the same position. Let them run `double-letter`.
- **Taking only side-by-side pieces.** Ask whether a letter in the middle may be dropped. Let them run `hello-gap`.
- **Saving the empty string.** Ask what the path that drops every letter holds. Let them run `single-letter`.
- **Not taking the letter back off.** Ask which letters are still kept when the next choice starts. Let them run `two-letters-typical`.

## Prerequisites

- A function that calls itself with the next position.
- Adding to the end of a list and taking the last item off again.
