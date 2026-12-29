## Keep a list of the slots tried

Two keys can want the same slot, and only one can have it. The other has to look elsewhere, in an order the question fixes. Some keys never find a place, so the search also needs a clear end.

We follow the rule as written. A key's home slot is `x mod n`. On try `i`, counting from 0, it looks at `(home + i * i) mod n`. If that slot is empty, the key takes it.

The jump always starts from the home slot, not from the slot just tried. The picture below inserts the keys of the first example. Watch the arrows for 20: both leave from slot 0.

<figure data-figure="jumps"></figure>

Finding the slot already full is called a collision. Jumping by growing squares after a collision is called quadratic probing.

The search ends in one other way: a slot comes up twice for the same key. To notice that, write down each slot the key tries. Before each new try, read the list to see whether the slot is on it.

This is correct, but the list is read again on every try. When `n` is 997, a key can try 499 slots before one repeats. Checking its list then takes about 124,000 reads for that one key. For `k` keys and `n` slots, that is O(k × n²) time in the worst case. The table and the list take O(n) space.

## Mark the slots tried

We never need the list in order. We only ask one thing: has this key tried this slot before? A set answers that in one look. An array with a yes or no for each slot works too.

So the tries stay the same, and only the check gets cheaper. For each key:

1. Start with an empty set.
2. Work out the slot, `(home + i * i) mod n`.
3. If the slot is in the set, stop. The key is skipped.
4. Otherwise add it to the set. If the slot is empty, store the key and stop.
5. If not, raise `i` by 1 and go back to step 2.

The picture below runs the second example. Watch the last key, 5. It meets slot 1 a second time, shown in orange.

<figure data-figure="repeat"></figure>

Slot 3 is empty at the end, yet 5 is skipped. Squares don't reach every slot. From slot 1, the jumps in a table of 4 only ever land on slots 1 and 2.

### Why it is correct

The code makes the tries in the order the question gives, and stops at the first empty slot or the first repeat. It always stops. There are only `n` slots, so by try `n + 1` at the latest, one of them has come up twice.

The near-miss is to skip the check and allow each key `n` tries. That ends too, but it can end in the wrong place. The picture below shows it on `n = 9` and `keys = [0, 1, 4, 9]`.

<figure data-figure="missed-repeat"></figure>

After the repeat at slot 0, the next jump reaches slot 7, which is new. The question says 9 had already lost its chance. So we must check for the repeat itself.

### Cost

Each key tries at most `n` different slots before a repeat, and each try is constant work. For `k` keys that is O(k × n) time. The table and the marks take O(n) space.
