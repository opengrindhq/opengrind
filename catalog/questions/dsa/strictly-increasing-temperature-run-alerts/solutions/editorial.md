## One pass that counts the run

An alert needs five readings in a row that go up. The fives overlap, so most readings belong to several of them.

The simplest way is to check every five. Take each position from 4 onwards, look back at the last five readings, and compare each with the one before it. If all four comparisons are rises, the position fires. That is correct, and with 100,000 readings it is at most about 400,000 comparisons.

But it repeats itself. The five that end at position 6 and the five that end at position 5 share four readings. Three of their four comparisons are the same. Only the comparison between 5 and 6 is new.

So we compare each new pair once, and remember one number. Call it the run: how many readings in a row go up and end at this one. The first reading of a run counts too. A higher reading adds 1 to the run. An equal or lower one starts the run again at 1, because that reading is the first of a new run.

**The last five readings all go up exactly when the run is at least 5.** So each position needs one comparison and one look at the run.

The picture below walks the third example. Watch the run start again at the level step and at each drop, then watch which positions turn green.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

The loop visits every position after the first. Position 0 can never fire, because it has no readings before it.

If the run is 5 or more, the last five readings are all inside it, so they all go up. If the run is shorter, those five would reach back past its first reading. Either the list starts there, or that reading did not rise. So the position can't fire.

A list with fewer than five readings needs no special case. Its run never reaches 5, so the result is empty.

Checking a stretch of fixed length as it moves along a list is called a sliding window. Here one number, often called the run length, stands in for the window.

### The traps

**Counting rises instead of readings.** Five readings have only four rises between them. The picture below counts rises and waits for five, so it misses an alert on `[2, 3, 4, 5, 6]`.

<figure data-figure="rises-short"></figure>

**Firing only when the run is exactly 5.** A longer run fires at every further position too. In the first example, positions 9, 10 and 11 all fire. Of those three, this slip finds only 9.

**Letting an equal reading count as a rise.** On six readings of 4, nothing goes up, so the result is empty. With `>=` in the comparison, positions 4 and 5 would fire.

### Cost

One pass makes one comparison for each reading after the first, so the time is O(n). Checking every five is O(n) as well, because five is fixed. The run saves only the repeated comparisons, about three in four. It would matter more if an alert needed thousands of readings.

Apart from the result, we keep only a few numbers, so the extra space is O(1).
