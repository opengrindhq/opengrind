## Carry out every round

The rows move in two directions, and some come back after a few rounds while others don't. It is hard to tell which by looking.

The simplest way is to do what the question says. Copy the grid and carry out `k` rounds on the copy. In each round, move even rows one place left and odd rows one place right. Then compare the copy with the grid you started with.

The picture below runs the fourth example. Watch what has happened to every row by the last round.

<figure data-figure="every-round"></figure>

This is correct, and the limits are small enough for it. With `m` rows of `n` places, each round moves `m × n` values. So `k` rounds take O(k × m × n) time, and the copy takes O(m × n) space.

Most of that work can be avoided. A row has `n` places, so `n` shifts take every value all the way round and home. This holds for any values. After that, the rounds only repeat themselves.

## Shift each row by k modulo its length

Since `n` shifts change nothing, only the shifts left over after the full turns count. That number is the remainder `k % n`. With `n = 6` and `k = 8`, one full turn uses 6 shifts, and only 2 count.

We don't need to build the shifted row either. Say the left-over count is 2 and the row moves left. Then place 0 receives the value from place 2, place 1 receives the value from place 3, and so on. Counting past the end wraps around to the front.

So the row comes back unchanged when each place already holds the value it would receive.

An odd row moves right instead. In a row of `n` places, moving right by `s` ends the same as moving left by `n - s`. One check then works for both kinds of row.

The picture below runs the first example. Each arrow brings a value to the place where it would land. Watch for the first place whose value would change.

<figure data-figure="one-pass"></figure>

Row 0 passes because its values repeat every two places. Row 1 fails at its first place, so the code returns `false` without checking the rest.

### Why it is correct

Full turns put every row back, so dropping them can't change the result. After the left-over shifts, each place receives exactly one value, and we know where it comes from. If every place receives the value it already holds, the grid is the same. If one place differs, the grid is different.

### Where it goes wrong

- **Using `k` without the remainder.** In Python, slicing a row past its end gives back the whole row, as if nothing had moved. On `[1, 2, 3]` with `k = 4` that returns `true`. The fourth shift really gives `[2, 3, 1]`, so the answer is `false`.
- **Accepting only full turns.** A row can come back sooner when its values repeat. `[6, 6]` is unchanged after one shift.
- **Stopping where the count passes the end.** The last places wrap around and need checking too. Take `[2, 7, 5, 7, 2, 7]` as an odd row, with `k = 8`. Its first two places match, and the first difference is at place 2, which receives its value from place 0.

### Cost

Each of the `m × n` places is checked at most once, in constant work. That is O(m × n) time, however large `k` is. Only a few numbers are kept, so it is O(1) space.
