## Pattern

Group items with a hash map, using the part you will search by as the key. Then each search is one lookup.

## Key insight

Every phrase that can follow this one starts with the same word: this one's last word. File the phrases by first word, and one lookup finds all of them.

## Questions that lead there

1. Show `question`. Which words decide whether two phrases can merge?
2. Can a phrase merge with one that comes before it in the list?
3. How would you find every merge with no cleverness at all? Show `every-pair`, then step through it.
4. What did each grey cell cost, and what did it give you? How many cells are there for 2,000 phrases?
5. Look at the row of "far side". What do its two green columns have in common?
6. If you could ask one question about the whole list instead of scanning it, what would you ask for "far side"?
7. How would you arrange the phrases beforehand so that the answer is ready? Show `grouping`, then step through it.
8. Show `lookup`, then step through it. How much work does the row of "door bell" take now?
9. In the first step, why is one of the two positions crossed out?
10. Why do we compare positions there, and not the texts?
11. Can two different pairs give the same merge? What takes care of that?

## Traps

- **Letting a phrase merge with itself.** Ask: "What does the lookup return for a phrase that starts and ends with the same word?" Let them run `self-pair-trap`.
- **Skipping equal texts, not equal positions.** Ask: "If the same phrase is in the list twice, are those two phrases or one?" Let them run `same-text-pair`.
- **Joining only with phrases later in the list.** Ask which of the two must come first in the list. Let them run `reverse-order`.
- **Writing the shared word twice.** Ask them to say the merged phrase out loud. Let them run `chain-three`.
- **Returning the same merge more than once.** Ask what happens when both halves appear twice. Let them run `dedupe-results`.

## Prerequisites

- Maps from a key to a list of values, and what a lookup costs.
- Sets, and sorting a list of strings.
- Splitting a string into words and joining words back.
