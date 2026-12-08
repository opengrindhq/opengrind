## Compare every pair of words

Link two words when they differ in exactly one position. Checking every pair gives the links, and a breadth-first search over them gives the answer. It is correct, but with 5,000 words there are about 12.5 million pairs, each compared letter by letter: O(n² × m) time and O(n²) space for the links, where m is the word length.

## Breadth-first search with one-letter changes

Start from `begin_word` and search in rounds. From a word, try every position with every letter, and keep each result that is still on the list. Remove a word from the list as soon as it is queued, so no word is ever queued twice. The first time `end_word` comes off the queue, the number of words on that route is the answer.

Walk through `pig` to `dog`, with `pog`, `dog`, `pot` and `dot` on the list:

| Round | Word taken from the queue | Words queued | Words so far |
|---|---|---|---|
| 1 | `pig` | `pog` (changing `i` to `o`) | 2 |
| 2 | `pog` | `dog` (changing `p` to `d`) and `pot` (changing `g` to `t`) | 3 |
| 3 | `dog`, first in the queue | none needed, it is the end word | 3 |

Every move costs one, so the first arrival is the shortest. Each word is queued once, and each costs 26 × m letter tries, each building a string of length m: O(26 × n × m²) time, O(n × m) space.
