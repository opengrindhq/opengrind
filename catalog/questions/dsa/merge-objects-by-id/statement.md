You are given two lists of strings, `first` and `second`. Each string holds one flat JSON object. Every object has the key `id`, and may have other keys. All values are integers.

Merge the two lists by `id` and return the result as one list of strings:

- An object whose `id` is in only one list goes into the result with the same keys and values.
- Two objects with the same `id` become one object. It has every key either of them has. When both have a key, the value from `second` wins, whatever it is, `0` and negative values included.
- The result is sorted by `id` in ascending numeric order.

<figure data-figure="question"></figure>

Every object, in the input and the output, is written as `{"key": value, "key": value}`: keys in double quotes, a colon and one space before each value, and a comma and one space between entries. In the input the keys may come in any order. In the output, `id` comes first and the other keys follow in ascending alphabetical order, where a key comes before any longer key that starts with it (`i` before `ic`). An object holding only its id is written `{"id": 7}`.

## Constraints

- Each list holds at most `10^5` objects. Either list, or both, may be empty.
- Each object has from 1 to 10 keys, `id` among them. No key repeats within an object.
- All objects in both lists hold at most `3 * 10^5` keys in all, `id` keys included.
- Ids are unique within each list. An id may be in both lists.
- Keys other than `id` are 1 to 3 lowercase letters, from `a` to `z`.
- Ids and values are integers from `-10^9` to `10^9`.
- Each string follows the format above exactly.
