## Count each value by rescanning

Copy the values into a list. For each node, count how many entries equal its value. If the count is more than one, unlink the node. Otherwise keep it.

This is correct, but each count scans the whole list again. With at most 300 nodes that is only about 90,000 steps, so it is fine here. In general it is O(n²) time and O(n) space.

## Count every value once, then filter

Walk the list once and count each value in a table. Then walk it again and unlink every node whose value has a count above one. Counting first means no removal can change a count.

This is O(n) time and O(n) space. Note that the table needs room for every distinct value.

## Skip whole runs in one pass

Place a placeholder node in front of the head. Keep a pointer `prev` on the last node that stays, and a pointer `node` on the one being checked.

When `node` and the node after it hold the same value, the value has a run. Move `node` past every node with that value, then point `prev.next` at the node that stops the run. Otherwise `prev` and `node` both move forward.

Take the list `4, 4, 6, 8, 8, 9`. The `4`s form a run, so `node` moves past both and `prev.next` points at `6`. `6` is kept, so `prev` moves onto it. The `8`s form a run, so `prev.next` points at `9`. The result is `6, 9`.

Each node is visited a constant number of times, so this is O(n) time. It uses only a few pointers, so O(1) space.
