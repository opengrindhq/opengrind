## Pattern

Scan a sequence once, classify each item into one of a few groups, and count per group. Stop early when a marker says the input has ended.

## Key insight

Each character falls into at most one group, so one check per character and a counter per group is enough. The marker, the dollar sign, decides where the reading ends, and everything after it is outside the task.

## Questions that lead there

1. Where does the reading stop? Which characters come after that point?
2. Can one character count toward two groups?
3. Which characters count as lowercase letters? Is a capital A one of them?
4. Which characters count as whitespace? Is a carriage return one of them?
5. What do you return if the text has no dollar sign?
6. What does an empty text give?

## Traps

- **Capital letters.** Ask: "Is a capital letter in the lowercase group?" Let them run `capitals-and-symbols`.
- **Reading past the marker.** Ask what should happen to the characters after the first dollar sign. Let them run `stop-at-dollar`.
- **Other whitespace.** Ask which whitespace characters the task names. Let them run `carriage-return`.

## Prerequisites

- Looping over the characters of a string.
- Comparing characters with a range check.
