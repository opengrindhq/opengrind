You have a collection of sticker types. Each sticker has a word of lowercase letters printed on it, and you have an unlimited supply of every type.

To spell a target string, cut letters from stickers and rearrange them however you like. A sticker can be used as many times as you need, and any letters you don't use are wasted.

Return the fewest stickers you need so that the letters you cut cover the target. Every letter of the target must be matched by a letter cut from a sticker, with at least as many copies of each letter as the target asks for. If the target can't be spelled, return `-1`.

## Constraints

- `1 <= stickers.length <= 50`
- `1 <= stickers[i].length <= 10`
- `1 <= target.length <= 15`
- Each sticker and the target use only lowercase English letters.
