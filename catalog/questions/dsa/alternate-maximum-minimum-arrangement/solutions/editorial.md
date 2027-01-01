## Pick the extreme each time

Every place asks for the largest or the smallest value left. Each value we place changes what is left.

The simplest way follows the words of the question. Keep a list of the values not placed yet. Look through all of them for the largest, take it out, and add it to the answer. Then look through the rest for the smallest. Keep taking turns until nothing is left.

The picture below does this on the second example. Watch the grid: it has one row for each place we fill, and one tinted cell for each value we looked at.

<figure data-figure="search-each"></figure>

It is correct, because each step finds exactly the value its place needs. But five values took 5 + 4 + 3 + 2 + 1 = 15 looks. For 100,000 values that is about 5 billion. The time is O(n²), and the copy of the values takes O(n) space.

Nearly all of that work finds something we already knew. The list came to us sorted, and the search never used it.

## Alternate from both ends

In a sorted list, the largest value is the last one and the smallest is the first. Take either of them away, and the values left are still sorted. So the next value we need is always at one of the two ends, and no search is needed.

Keep two positions. `low` is the first value not placed yet, and `high` is the last. Copy the value at `high` and move `high` one place left. Then copy the value at `low` and move `low` one place right. Keep taking turns. Two positions that move toward each other like this are called two pointers.

The picture below runs this on the same example. The grid now has one tinted cell in each row. The crossed cells are values that were still waiting, but that the step never had to look at.

<figure data-figure="read-ends"></figure>

### Why it's correct

The values not placed yet are always the ones from `low` to `high`. They sit side by side in a sorted list, so the largest is at `high` and the smallest is at `low`. Each step copies exactly the value its place needs.

Each step also moves one position past the value it copied. So no value is copied twice, and none is skipped.

Equal values need no special care. If the largest value appears three times, the copies sit next to each other at the right end. They are taken one at a time.

### The last value

The loop must run while `low <= high`. When the two positions meet, one value is still waiting. A loop that stops at `low < high` leaves it out.

Placing the values in pairs has the same trap. On `arr = [1, 2, 3]`, one pair gives 3 and 1, and the 2 in the middle is lost. The answer is `[3, 1, 2]`.

### Cost

Each step places one value with constant work, so the time is O(n). The new list takes O(n) space. Beyond it, the code keeps only two positions and whose turn it is, so the extra space is O(1).
