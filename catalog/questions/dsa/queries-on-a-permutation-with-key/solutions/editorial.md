## Move the value in a list

Each query changes the list, so the next answer depends on every move before it. A number's starting position soon stops being true.

The simplest way is to do what the question says. Keep a real list. For each query, scan for the number, record its position, take it out and put it back at the front.

The picture below runs the first example, `queries = [2, 4, 4, 1]` with `m = 4`. Watch the blue numbers. They were in front of the number asked for, and every one of them shifts back a place.

<figure data-figure="shift-list"></figure>

One query scans up to `m` numbers and shifts up to `m` numbers. With `q` queries that is O(m × q) time, and O(m) space for the list. At this question's limits it is a million steps or two, which is fast enough.

It doesn't grow well, though. With 100,000 numbers and 100,000 queries, it could take 10 billion steps. An interviewer will often ask for something better.

## Count the occupied slots in front with a binary indexed tree

The picture above shows two things. A number's position is how many numbers are in front of it. And most of the work is shifting those numbers back to make room.

So make the room before we start. Lay out a row of `q + m` slots. The numbers 1 to `m` sit in the last `m` slots, and the first `q` are free, one for each query. A queried number moves to the free slot just before all the others, and nothing else has to move.

The picture below runs the same queries this way. The crossed-out slots are empty. The answer is how many numbers are left before the one asked for.

<figure data-figure="free-slots"></figure>

A second list, `slot`, remembers which slot each number is in. So finding a number takes no scan. What is left is the counting, and scanning the row for it would be slow again.

### Counting without a scan

We need a count of the occupied slots before slot `s`, and those slots change at every query. So we keep counts of short stretches of slots, called blocks.

Block `k` ends at the `k`-th slot, which is slot `k - 1`. It covers as many slots as the smallest power of two in `k`. Since 6 = 4 + 2, block 6 covers two slots. In code that length is `k & -k`.

The picture below shows the blocks, then what one count reads and one move changes.

<figure data-figure="blocks"></figure>

- **To count** the first `k` slots, add block `k`, then step down by its length. Stop at 0.
- **To change** the `k`-th slot, fix block `k`, then step up by its length. Stop past the end.

These blocks are a binary indexed tree, also called a Fenwick tree. The slots before slot `s` are the first `s` slots, so the count starts at block `s`.

The picture below answers the same queries with the counts beside the blocks. The blue counts before the move add up to the answer.

<figure data-figure="with-blocks"></figure>

### Why it's correct

Read the row from left to right and skip the empty slots: that is always the current list. It is true at the start. A query takes one number out and puts it before all the others, which is the move the question asks for. The rest keep their order, because they never leave their slots.

There are `q` free slots and each query uses one, so they never run out.

The usual slip is moving the number but not writing down its new slot. The picture below runs that version on `queries = [2, 2, 2]` with `m = 3`.

<figure data-figure="stale-slot"></figure>

It returns `[1, 2, 3]`, but the answer is `[1, 0, 0]`. The tests with a repeated query catch it.

### Cost

The row has `m + q` slots, and one count or one change touches at most about log₂(m + q) blocks. Setting up makes `m` changes. Each query makes one count and two changes. So the time is O((m + q) log(m + q)). The blocks and the remembered slots take O(m + q) space.
