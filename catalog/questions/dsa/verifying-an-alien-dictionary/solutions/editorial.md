## Compare every pair of words

Translate each word into the places of its letters in the custom order. Then check every earlier word against every later one. Tuples compare the usual way, so a shorter prefix sorts first.

This is correct, since a sorted list has every earlier word at most every later word. It takes O(n² · L) time for `n` words of length up to `L`, and O(n · L) space for the translated words. At these limits it is fast enough, but it checks many pairs that the rest of the list already implies.

## Compare neighbours with a position table

Build a table once: each letter maps to its place in the order. Then go through neighbouring pairs only. For each pair, find the first place where the letters differ. If they differ, the earlier place must belong to the first word. If they never differ, the first word must not be the longer one.

Neighbours are enough. If each neighbour pair is in order, the whole list is in order.

On the first example, `kite`, `kiwi`, `mouse`, with the usual alphabet:

| Pair | First difference | Places | In order? |
|---|---|---|---|
| kite, kiwi | third letter, t and w | 19 and 22 | yes |
| kiwi, mouse | first letter, k and m | 10 and 12 | yes |

Both pairs are in order, so the answer is `true`.

The loop reads each letter of each word at most once, so the time is O(n · L) and the space is a fixed 26-slot table.
