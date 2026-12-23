## Scan for the best word, k times

A word can lead halfway through the list and lose by the end. So we can't choose any word until all of them are counted.

Walk the list once, and keep a table from each word to how many times it has come up. A table that finds a value by its key like this is called a hash map. The picture below counts the fourth example, with `k = 3`. Watch the order the piles end up in.

<figure data-figure="count"></figure>

The piles stand in the order the words first came up, which is not the order we need. `milk` and `bread` tie at 2, and the answer must put `bread` first.

The direct way is to look over every word and take the best one: the highest count, or the first in the alphabet when counts tie. Then look again for the next one, until there are `k`. Compare the rows in the next picture.

<figure data-figure="scan"></figure>

It is correct, because each look takes the best word still left. But the counts never change between looks, so each look repeats the one before. With `n` words, `d` of them different, counting takes O(n) time and the looks take O(k × d). The table takes O(d) space.

## Sort the distinct words once

The order between two words is fixed as soon as the counts are done. So one sort can settle every place at once.

The sort needs both rules in one key. They pull in opposite directions: counts go from high to low, but letters go from a to z. Putting a minus sign on the count turns it round, so both parts now go from small to large. The key is `(-count, word)`. Two keys are compared by their first parts, and by the word only when those tie.

The picture below makes each key. Watch what happens when two counts are equal.

<figure data-figure="key"></figure>

The first `k` words of the sorted list are the answer. In the next picture, watch where the last step stops: `eggs`, `rice` and `tea` all have count 1, and only one place is left.

<figure data-figure="take"></figure>

### Why it is correct

The key puts one word before another exactly when the question does. Different words never have equal keys, so there is only one sorted order. Any word after the first `k` has a lower count than the last one taken, or the same count and a later place in the alphabet.

Two shortcuts break the ties:

- **Sorting by count alone.** In Python or JavaScript, tied words then stay in the order they were first seen. On `["zeta", "alpha", "beta"]` with `k = 1`, that returns `zeta`, but the answer is `alpha`.
- **Sorting by `(count, word)` and reversing.** The reverse turns the alphabet round too. On `["kiwi", "apple", "kiwi", "apple", "fig"]` with `k = 2`, that puts `kiwi` before `apple`.

### Cost

Counting reads each word once, which is O(n). Sorting the `d` different words takes O(d log d) time. The table and the sorted list take O(d) space.

The sort also orders words we never return. When `d` is large and `k` is small, a heap avoids that. A heap is a structure that keeps its smallest or largest item ready to remove. Keep the best `k` words in it, with the weakest ready to drop when a better one comes. That takes O(n + d log k) time. With at most 500 words, the sort is simpler and fast enough.
