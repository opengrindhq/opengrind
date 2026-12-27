## Pattern

String parsing by position: find the few characters that matter, then turn each rule into a comparison of their positions.

## Key insight

Every rule is about the only @ or the final dot. If the final dot is not after the @, no dot is, so one comparison answers for all of them.

## Questions that lead there

1. Show `question`. Which rule does each rejected address break?
2. Which characters of an address do the four rules mention? Do the letters in between matter?
3. Three of the rules say "the @". What has to be true before that makes sense?
4. The @ must have something on both sides. How do you check that with one number?
5. An address may have five dots. Which single dot tells you whether any dot comes after the @? Why that one?
6. How many characters follow a dot at position 5 when the length is 8? What is the formula?
7. Put the checks in order. Show `every-rule`, then step through it, and ask what each brace is about.
8. What would happen if we only asked whether a dot exists? Show `dot-ignored`, and stop before the last step to ask for its answer.
9. Which one comparison repairs it? Show `dot-too-early`.
10. What does the search return when there is no dot? Does the comparison still work?

## Traps

- **Taking a dot from anywhere.** Ask: "Which side of the @ is that dot on?" Let them run `dot-before-at`.
- **Using the first dot.** The name may have a dot of its own, and then a good address is rejected. Let them run `dots-both-sides`.
- **Counting the dot itself.** The length minus the dot's position is one too many. Let them run `one-letter-tld`.
- **Finding an @ without counting.** A search stops at the first one and never sees the second. Let them run `two-ats`.
- **Forgetting the first position.** Every other rule holds when the address starts with the @. Let them run `at-first`.

## Prerequisites

- Positions in a string, counted from 0, and its length.
- Searching a string from the left and from the right.
