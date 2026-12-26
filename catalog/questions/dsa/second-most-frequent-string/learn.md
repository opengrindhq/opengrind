## Pattern

Count every word in one pass, then rank the distinct words by their counts.

## Key insight

One pass can count every word at once, if each distinct word has its own count. After that only the order matters. No two counts are equal, so the ranking has no ties. Exactly one word stands above the second one, and that second word is the answer.

## Questions that lead there

1. Show `question`. How often does each word appear, and which one is second?
2. How would you do that with no cleverness at all? How many times would you read the list?
3. What would you have to keep to count every word in a single read? Show `count`, then step through it.
4. Which word was second halfway through? When is it safe to name the second one?
5. Show `rank` with only the counts. Is the second row the answer? Why does that word stand there?
6. What order should the rows be in? Step through the rest of `rank`.
7. How many words stand above the second row, and why can't there be a tie?
8. What if the lowest count came first? Would the second word still be right? Show `wrong-end`, then step through it.
9. What should happen when there is only one distinct word?
10. All the counts are different. How many distinct words can a list of 1,000 words hold?

## Traps

- **Taking the second word to appear.** Ask: "Does coming up early say anything about how often a word appears?" Let them run `first-seen-trap`.
- **Ranking from the wrong end.** Ask: "Does your order start with the highest count or the lowest?" Let them run `two-words`.
- **Reading a second place that isn't there.** Ask what the ranking looks like when the list holds one word. Let them run `lone-word`.
- **Checking the length of the list, not the number of distinct words.** Ask: "Can a long list still have no second word?" Let them run `repeats-one-word`.
- **Changing the case.** Ask: "Are Apple and apple the same string here?" Let them run `case-matters`.

## Prerequisites

- Counting with a hash map or dictionary.
- Sorting a list by a value worked out for each item.
