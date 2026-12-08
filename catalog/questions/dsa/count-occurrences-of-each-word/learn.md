## Pattern

Read the items one at a time and keep a running tally for each distinct item.

## Key insight

Once you know a word, its count can be updated in one step. Looking back at every earlier word is what makes a count slow.

## Questions that lead there

1. What separates one word from the next? Is a run of several spaces one separator or several?
2. What does splitting a string with two spaces in a row give you?
3. For each word, how do you find out how many times you have already seen it?
4. How many earlier words would you look at for each new word?
5. What kind of lookup gets you the count without that scan?

## Traps

- **Counting the gaps.** Ask: "What does your split give for two spaces in a row?" Let them run `double-spaces`.
- **Mixing up case.** Ask: "Are Go and go the same word here?" Let them run `mixed-case`.
- **Empty input.** Ask: "What should a string of only spaces return?" Let them run `only-spaces`.

## Prerequisites

- Splitting a string into pieces and reading the pieces in order.
- Looking up and updating a value by key.
