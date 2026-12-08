A scenic place has a name and a score. Every name is unique among the places and is made of 1 to 10 lowercase letters. Places are ranked from best to worst: a higher score ranks better, and when two scores are equal, the place with the lexicographically smaller name ranks better.

Build a tracker that takes places one at a time and answers ranking queries.

- `SORTracker()` starts with no places.
- `add(name, score)` adds a place with that name and score.
- `get()` returns the place at position `i` in the ranking of all places added so far, where `i` is the number of `get` calls made so far, including this one. So the first call returns the best place, the second call returns the second best, and so on.

The input never asks for more `get` calls than there are places added at that moment, so every query has an answer.

## Constraints

- `1 <= name.length <= 10`, and `name` consists of lowercase English letters
- `1 <= score <= 10^5`
- At any time, the number of `get` calls does not exceed the number of `add` calls
- At most `4 * 10^4` calls in total are made to `add` and `get`
