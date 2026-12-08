A word's abbreviation is fixed, so the work is to group the dictionary by abbreviation and then answer each call from one group.

## Scan on every call

For each call, compute the abbreviation of `word`. Then go through the whole dictionary. If some word has that abbreviation and is not `word` itself, the answer is false. Otherwise it is true. This is correct, because it checks every possible clash.

It is slow. Each call reads all n dictionary words, so the total is O(n) per call. With 30,000 words and 5,000 calls, that is far too many steps.

## Group by abbreviation

At construction, work out the abbreviation of each dictionary word once. Store each abbreviation with the set of distinct words that carry it. A set keeps a repeated word once, so a word listed twice is still one word.

For a call, look up the group for `word`'s abbreviation. If there is no group, the answer is true. If the group holds only `word`, the answer is true. Otherwise it is false. Building takes time proportional to the total length of the dictionary, and each call takes time proportional to the length of `word`.

Walk-through with `deer`, `door`, `cake`, `card`: `deer` and `door` both give d2r, so the group for d2r is {deer, door}. A call for `dear` has d2r, and the group holds words other than `dear`, so the answer is false. A call for `cart` has c2t, which has no group, so the answer is true.

Two bugs to avoid: counting a repeated dictionary word as a clash, and answering false just because the abbreviation exists.
