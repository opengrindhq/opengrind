## Pattern

Frequency counting: read the items once and keep one count for each distinct item, in a hash map.

## Key insight

The count kept for a word already covers every earlier copy of it. So a new copy only adds 1, and nothing is read twice.

## Questions that lead there

1. Show `question`. The grey boxes are spaces. How many words are there, and how many entries?
2. How would you count the copies of the first word, with nothing stored? Now do that for every word.
3. Show `rescan`, then step through it. Why is nothing added to the answer in the last two steps?
4. Those two steps still read the whole list. What did they learn that we didn't know?
5. So what would you like to remember about each word as you read?
6. Before counting, you need the words. What lies between two spaces that touch?
7. Show `split-every-space`, then step through it. Which entry should not be there, and how do you keep it out?
8. Show `one-reading`, then step through it. When the second `to` arrives, how do we know its count without reading back?
9. After any step, which words are the counts right for?
10. Show `lower-case`, then step through it. How many different words did the string have?

## Traps

- **Counting the empty pieces.** Ask: "What does your split give for two spaces in a row?" Let them run `double-spaces`.
- **Making the words lower case.** Ask: "Are Go and go the same word here?" Let them run `mixed-case`.
- **Searching the string for the word's letters.** Ask: "Do the letters a1 inside the word a1b count as a copy of a1?" Let them run `letters-and-digits`.
- **Returning an entry when there are no words.** Ask: "What should a string of only spaces return?" Let them run `only-spaces`.

## Prerequisites

- Splitting a string into pieces and reading the pieces in order.
- Hash maps: storing a number under a word and finding it again.
