You are given a `sentence` and a list of `tags`. Find the tags that appear in the sentence as whole words.

Words are separated by one or more spaces. A tag counts when it equals a whole word, ignoring letter case. A tag that only sits inside a longer word does not count.

<figure data-figure="question"></figure>

Return the tags that count, in the order they were given and spelled as they were given. Each tag is returned once, however often its word appears. If none count, return an empty list.

## Constraints

- `1 <= sentence.length <= 10^5`
- `sentence` holds only letters, digits and spaces. It may start or end with spaces, or hold nothing else.
- `1 <= tags.length <= 10^4`
- `1 <= tags[i].length <= 20`
- Each tag holds only letters and digits.
- No two tags are equal when case is ignored.
