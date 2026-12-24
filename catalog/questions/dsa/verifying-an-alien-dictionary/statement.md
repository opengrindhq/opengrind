Some words are written in an alien language. It uses the usual 26 lowercase letters, but in an order of its own. You are given that order as the string `order`, earliest letter first.

To compare two words, read them from the left and find the first position where their letters differ. The word whose letter comes earlier in `order` goes first. If no letter differs before one of the words ends, the shorter word goes first.

You are also given a list, `words`. Return `true` if it is sorted by this rule, and `false` otherwise. Two equal words may stand in either order, so they count as sorted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 20`
- `order.length == 26`
- Every word uses only lowercase English letters, and `order` holds each of the 26 letters exactly once.
