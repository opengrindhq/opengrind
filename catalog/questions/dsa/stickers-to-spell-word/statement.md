You have some types of sticker. Each type has a word printed on it, and you have as many stickers of each type as you like.

You want to spell the string `target`. Cut letters out of stickers and put them in any order. Letters you don't use are wasted.

<figure data-figure="question"></figure>

Return the fewest stickers that give every letter of `target`, with as many copies of each letter as `target` has. If no number of stickers can spell it, return `-1`.

## Constraints

- `1 <= stickers.length <= 50`
- `1 <= stickers[i].length <= 10`
- `1 <= target.length <= 15`
- Each sticker and the target use only lowercase English letters.
- Two sticker types can have the same word.
