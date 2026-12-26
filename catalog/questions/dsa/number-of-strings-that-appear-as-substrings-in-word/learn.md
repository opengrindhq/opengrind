## Pattern

Substring matching: ask the same yes or no question about each pattern, and count the yes answers.

## Key insight

A pattern is in the word exactly when some window of its length equals it, at any start. Whether it counts depends only on that pattern and the word. So each pattern in the list gets its own question, repeats included.

## Questions that lead there

1. Show `question`. Pick one pattern. Is it in the word, and what did you look at to decide?
2. How many letters of the word do you compare with a pattern of two letters? At which starts can such a window sit?
3. Show `all-windows`, then step through it. When can we stop looking for a pattern? When are we sure it is not there?
4. What if the pattern is longer than the word? How many windows fit then?
5. Now treat all that looking as one yes or no question. What is left to write? Show `each-pattern`, then step through it.
6. `go` sits in `gogo` twice. How much does one `go` in the list add?
7. Is it enough to ask whether the word starts with the pattern? Show `front-only`, and ask for the right count before the last step.
8. The same pattern is listed three times. How much does it add? Show `skip-repeats`, then step through it.
9. How many letters can this compare, for P patterns, a word of W letters and patterns of up to L letters?

## Traps

- **Looking only at the front of the word.** Ask at which starts the pattern could sit. Step through the first wrong turn, then let them run `middle-run-trap`.
- **Skipping a repeated pattern.** Ask what the statement says about a pattern listed twice. Step through the second wrong turn, then let them run `repeated-entries`.
- **Stopping one start early.** Ask for the last start where the window still fits. Let them run `suffix-family`.
- **Going on after a match.** Ask how much one pattern may add. Let them run `example-2`.
- **A pattern longer than the word.** Comparing only the letters that overlap would say yes. Let them run `longer-pattern`.

## Prerequisites

- Taking a piece of a string by its start and length.
- Counting while looping over a list.
