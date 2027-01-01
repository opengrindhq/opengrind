## Walk k steps from every letter

Counting forward is easy until the count runs off the end of the string. Then it must carry on from the front, perhaps many times.

The simplest way is to do what the question says. Start at position `i` and move one place at a time, `k` times. When a move steps off the end, go back to position 0. The letter where the walk stops is the new letter for position `i`.

The picture below walks the first example, `hello` with `k = 2`. Each row of the grid is one position's walk. Watch the walks that start at positions 3 and 4, which go past the end.

<figure data-figure="walk"></figure>

The result goes into a new string. The walks still to come must read the original letters, so `s` itself can't change.

Each of the `n` letters takes `k` steps. That is O(n × k) time and O(n) space for the result. With 100 letters and `k = 10,000`, it takes a million steps. Most of them go round the same 100 letters again and again.

## Jump straight to the landing place

A full lap of the loop ends where it began. So we can skip the full laps and keep only what is left over.

Count places from the front of the string. Position `i` is place `i`, and `k` steps later we are at place `i + k`. That number may be far past the end. Divide it by the length `n`, and the remainder is the position we land on:

`spot = (i + k) % n`

The picture below uses `wolf` with `k = 9`. The grid keeps counting along the loop, one lap on each row. Every number in a column has the same remainder, so it is the same letter. Watch each jump land on a lower row, while only its column picks the letter.

<figure data-figure="jump"></figure>

### Why it's correct

Dividing by `n` takes away whole laps. Each lap is `n` steps and returns to the same letter, so removing it can't change where the walk stops. What is left is from 0 to `n - 1`, which is always a real position.

### Near misses

Taking away `n` once is not enough. For `wolf` with `k = 9`, position 0 reaches place 9. One lap less is 5, still past the end. The remainder takes away every full lap at once.

The letters move along the string, not along the alphabet. With `k = 1`, `cab` becomes `abc`. Shifting each letter in the alphabet would give `dbc`.

### Cost

Each letter takes one sum, one remainder and one lookup. That is O(n) time, however large `k` is. The new string takes O(n) space.
