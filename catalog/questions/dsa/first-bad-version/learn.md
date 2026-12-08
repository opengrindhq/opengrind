## Pattern

A yes-or-no test that flips once, from good to bad. Keep the part of the range that still holds the flip, and halve it at every check.

## Key insight

Once a version is bad, every later version is bad. So one check tells you which side the first bad version is on. A good check rules out everything up to it. A bad check keeps that version as a candidate.

## Questions that lead there

1. Once a version is bad, what can you say about every version after it?
2. If a version is good, where can the first bad one be?
3. If a version is bad, is it the first bad one? What might come before it?
4. How many versions are left after each check? How many checks does that take for about 2 billion versions?
5. When does the range shrink to one version, and what is that version?

## Traps

- **Stopping at the first bad version you find.** Ask: "Could an earlier version also be bad?" Let them run `any-bad-trap`.
- **Dropping the version just checked when it is bad.** Ask: "Is that bad version still a possible answer?" Let them run `drops-middle`.
- **Adding the two ends directly and overflowing, or leaving out the last version.** Ask what happens when n is the largest allowed. Let them run `top-limit-bad`.
- **Leaving out the last version.** Ask what the answer is when only the final version is bad. Let them run `last-version-bad`.

## Prerequisites

- Searching a sorted range by checking its middle.
- Keeping a low and a high end that bound the answer.
