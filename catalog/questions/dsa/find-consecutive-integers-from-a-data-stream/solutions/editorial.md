## Check the last k numbers on every call

Each answer is about the last `k` numbers, and those change with every call. The hard part is answering 100,000 times without reading `k` numbers each time.

The simplest way is to keep every number in a list. On each call, look at the last `k` and stop at the first one that isn't `value`. If fewer than `k` have arrived, the answer is `false`.

The picture below runs the fourth example, where `value` is 4 and `k` is 3. Watch the 9. It makes three calls in a row return `false`, until it is no longer among the last three.

<figure data-figure="check-window"></figure>

It is correct, because it reads exactly the numbers the question asks about. But two calls in a row share all but one of those numbers. When they all match, each call reads all `k` again.

With 100,000 calls and a `k` of 50,000, that is billions of reads. Each call takes O(k) time, and the list takes O(n) space for `n` numbers.

## Count the run of matches ending at the newest number

Look at the 9 again. Any window that reaches back past it also holds it, so that window can't be all 4s. Once a wrong number arrives, everything before it is useless for good.

So we don't need the numbers. We need one count: how many matches in a row end at the newest number. Call it `run`.

- The new number equals `value`: `run` goes up by one.
- It is anything else: `run` goes back to 0.

The last `k` numbers all match exactly when `run` is at least `k`. The picture below makes the same calls. Watch `run` and the crossed-out numbers.

<figure data-figure="count-in-a-row"></figure>

### Why it's correct

`run` counts back from the newest number to the last wrong one, or to the start of the stream. If `run` is `k` or more, the last `k` numbers are all inside that stretch, so they all match.

If `run` is less than `k`, there are two cases. Either the last `k` numbers include a wrong one, or fewer than `k` have arrived. Both answers are `false`, so the code needs no separate check for a short stream.

### Where it goes wrong

A near miss is to count every match and never go back to 0. The picture below tries that on the stream 4, 3, 4 with a `k` of 2.

<figure data-figure="count-never-restarts"></figure>

Two 4s have arrived, but they aren't next to each other. The right answer to the last call is `false`.

Two smaller slips are just as easy. Going back to 1 counts the wrong number itself as a match. And testing `run == k` fails when a run grows past `k`, as in call seven of the fourth example.

### Cost

Each call does one comparison, one update and one more comparison, whatever `k` is. That is O(1) time. The object holds three integers and no list, so it takes O(1) space.
