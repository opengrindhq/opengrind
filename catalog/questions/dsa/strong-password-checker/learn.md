## Pattern

Several separate fixes, each with its own price, that interact through one shared resource: the edits. Pay for the cheapest fixes first.

## Key insight

Each problem in the password is priced separately: missing kinds, stretches that need replacements, and length. Length is the odd one. When the password is too long, the forced deletions can shorten stretches, and a stretch only saves a replacement once it has shrunk enough. Some stretches are cheaper to shorten than others, so the deletions go to those first.

## Questions that lead there

1. List what makes this password weak. Which of those problems can one edit solve, and which need several?
2. A stretch of equal characters needs a replacement. How many replacements does a stretch of length 7 need, and how many does one of length 9 need?
3. Too long means some characters must go. Which deletion inside a stretch makes it need one fewer replacement?
4. Does every stretch cost the same to shorten? Work out the cost for each remainder when the length is divided by three.
5. What is left after spending the deletions cheapest first, and how do the missing kinds fit in?

## Traps

- **Skipping the kinds.** A password can be long enough and free of repeats and still lack a kind of character. Ask which rule it breaks. Let them run `no-kinds-no-repeats`.
- **Adding the fixes together.** A replacement can also supply a missing kind, so the two costs overlap. Ask whether one edit can do both jobs. Let them run `ten-lowercase`.
- **Treating every deletion as one saving.** A stretch of five needs more than one deletion before it saves a replacement. Let them run `long-run-costly`.

## Prerequisites

- Scanning a string for runs of equal characters.
- Dividing by three and reading the remainder.
- Reasoning about which of several fixes is cheapest.
