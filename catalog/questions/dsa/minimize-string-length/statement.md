You have a string `s` of lowercase English letters. You can shorten it with two operations, in any order and as many times as you like, or not at all:

- Pick a position `i`. Delete the nearest copy of the letter `s[i]` to the left of `i`, if there is one.
- Pick a position `i`. Delete the nearest copy of the letter `s[i]` to the right of `i`, if there is one.

The letter you picked stays. The nearest copy may have other letters between it and `i`. After a deletion, positions are counted in the shorter string.

<figure data-figure="question"></figure>

Return the length of the shortest string you can reach.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only lowercase English letters
