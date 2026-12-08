A run is a block of the same letter repeated next to itself. For example, the word `hheelll` has three runs: `hh`, `ee` and `lll`.

You are given a string `s` and a list of query words `words`. A query word is stretchy when it can be turned into `s` by repeating these steps any number of times:

- Pick a run in the word and add copies of its letter to that run.
- The run must have three or more letters after the copies are added.

Letters are only ever added, never removed, and the order of the letters never changes.

Return the number of query words that are stretchy.

## Constraints

- `1 <= s.length, words.length <= 100`
- `1 <= words[i].length <= 100`
- `s` and `words[i]` consist of lowercase English letters.
