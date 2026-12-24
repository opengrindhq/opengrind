A run is a block of one letter repeated, as long as it can be. The string `hheelll` has three runs: `hh`, `ee` and `lll`.

You are given a string `s` and a list of query words `words`. A query word is **stretchy** if it can be turned into `s` with this step, used any number of times, or not at all:

- Pick a run in the word and add copies of its letter to it. The run must then have three or more letters.

Letters are never removed.

<figure data-figure="question"></figure>

Return the number of query words that are stretchy. A word that appears more than once counts each time.

## Constraints

- `1 <= s.length, words.length <= 100`
- `1 <= words[i].length <= 100`
- `s` and `words[i]` hold only lowercase English letters.
