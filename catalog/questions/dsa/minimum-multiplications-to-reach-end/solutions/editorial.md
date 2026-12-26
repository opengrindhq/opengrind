## Search in rounds, trying every number in the list

Growing the value toward `end` sounds easy, but the remainder can shrink it at any step. So a value above `end` may still lead there, and dividing back from `end` doesn't tell you where you came from.

The plain way is to try every sequence of steps. With `n` numbers in the list there are `n` choices at each step, so the number of sequences multiplies by `n` every time. Most of them meet at the same few values and repeat the same work.

**What you can do next depends only on the value you hold, not on how you got it.** So each value needs to be explored only once. We go in rounds: all values one step away, then all values two steps away, and so on. The picture below goes from 1 to 36 with the numbers 2 and 3. Watch the values where two arrows meet.

<figure data-figure="rounds"></figure>

This is breadth-first search. A queue, a line where values join at the back and leave from the front, keeps the rounds in order. `dist` holds the number of steps to each value, or -1 if we haven't reached it.

### When the end can't be reached

There are only 100,000 values, so the search can't go on forever. If no value is left waiting, the answer is -1. The picture below runs out of new values.

<figure data-figure="runs-out"></figure>

### Why it's correct

A round holds every new value that one more step can reach. So the round in which a value first appears is its fewest steps. A later arrival has the same choices ahead and at least as many steps behind it, so skipping it loses nothing. The first time we produce `end`, we can return.

### Traps

- **No step needed.** When `start` equals `end`, return 0 before searching. The search only looks at products, so on `same-start-end` it would return -1.
- **Dropping values above `end`.** The remainder can bring them back down. On `big-start-small-end` that returns -1, and the answer is 5.
- **The wrong remainder.** Dividing by 10,000 looks close enough, but loses a digit. On `wrap-around` it returns -1, and the answer is 1. The picture below shows the lost digit.

<figure data-figure="five-digits"></figure>

### Cost

Each of the 100,000 values is taken at most once and tries all `n` numbers. That is O(100000 × n) time, up to a billion tries. The distances and the queue take O(100000) space.

## Drop the repeats first

`arr` can hold 10,000 numbers and only a few different ones. The second 2 in the list can only give products the first 2 already gave. **So keep each different number once, and search exactly as before.** The picture below runs the first version on the list 2, 2, 2, 4, then takes the repeats out.

<figure data-figure="repeats"></figure>

### Why it's correct

Dropping a repeat removes no product, so every round holds the same values as before. The answer can't change.

### Cost

Let `d` be the count of different numbers. The search takes O(100000 × d) time and still O(100000) space. On `repeats-heavy`, 10,000 numbers shrink to nine. When all the numbers differ, `d` equals `n` and dropping repeats saves nothing.
