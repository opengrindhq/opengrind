## Try every cut by recursion

A run of the same key hides where one letter stops and the next begins. A long string can hide far too many messages to list. So we count them without listing them.

Start with the first letter. It takes one press, or two, and so on. It stops when the key changes, or when the key has no more letters. Whatever it takes, the presses after it are the same question on a shorter string.

So `ways(start)` counts the messages for the presses from position `start` to the end. It tries each first letter and adds up what the rest can spell. When nothing is left, the message is finished, and that counts as one way.

The picture below runs this on the third example, `3337`. Each line is the presses of the first letter a call took. Watch the tinted boxes: the same rest is counted from scratch each time it comes up.

<figure data-figure="calls"></figure>

It is correct, because every first letter is tried at every call. But on a run of one key, each extra press can almost double the calls. That is O(2^n) time for `n` presses. It uses O(n) space, for the calls waiting on each other.

## Count each run of keys

Each count should be worked out once. Two facts make that easy, and the pictures show them on the fourth example, `44449999`.

**The last letter sorts the messages.** Take only the four presses of 4. The picture below lists their messages, grouped by the last letter.

<figure data-figure="last-letter"></figure>

Take the last letter away, and what is left is a message for fewer presses. So the count for `t` presses is a sum: the counts for `t - 1`, `t - 2` and `t - 3` presses. Keys 7 and 9 have a fourth letter, so they add the count for `t - 4` too.

**A change of key separates the messages.** No letter uses two keys. So the choice made for the fours says nothing about the nines.

<figure data-figure="blocks"></figure>

Now put them together. Split the string into blocks of one key. For each block, fill a row of boxes from the front, where `ways[t]` counts the messages for its first `t` presses. Then multiply the answer by the block's last box.

Step through the picture below. Compare the last box of each row. On key 4 the last letter can't reach back to the first box; on key 9 it can. That is why four presses give 7 on one key and 8 on the other.

<figure data-figure="boxes"></figure>

Building each count from smaller counts already worked out is called dynamic programming.

### Why it's correct

Every message for `t` presses has exactly one last letter. So it is counted in one of the boxes added, and in only one. Those boxes are already final when they are read. Across blocks, every pair of choices gives a different message, so multiplying counts each message once.

The usual slip is to give every key three letters. On `99999` that returns 13, but the answer is 15: it misses Z before a W, and Z after one.

The counts also grow very fast. Take the remainder at every box and after every multiplication, not only at the end.

### Cost

Each press fills one box, and a box adds at most four others. That is O(n) time. The boxes for one block take O(n) space when the whole string is a single key.
