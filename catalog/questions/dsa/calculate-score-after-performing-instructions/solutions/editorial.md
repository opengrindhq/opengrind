## Keep a list of what ran

Following the instructions is the easy part: add and go on by one, or jump. The hard part is knowing when to stop. Leaving the arrays is easy to see. Running an index a second time is not, because nothing in the arrays says what has run.

So write it down. Keep a list of the indices that ran. Before running an index, read through the list. If the index is there, the run is over. If not, run it and add it to the list.

The picture below uses the fourth example. Each step checks one index. Its row in the grid has one blue cell for each entry of the list we read.

<figure data-figure="read-the-list"></figure>

This gives the right score, but watch the rows grow. Every new index is compared with every index before it. Here 7 checks cost 17 looks. With 100,000 instructions that all add, it is about 5 billion looks.

That is O(n²) time in the worst case, and O(n) space for the list. We want the answer to "has this index run?" without reading a list.

## Mark each index as it runs

There are only `n` indices, and each one either has run or hasn't. So give each index its own mark: an array `visited` of `n` values, all false at the start. To check index `i`, read `visited[i]`. That is one look, however long the run has been.

Now each pass of the loop is short:

1. Stop if `i` is outside the arrays or `visited[i]` is true.
2. Mark `i`.
3. For "add", add the value and go to `i + 1`. For "jump", go to `i + values[i]`.

The picture below runs the same example. Watch the jump from index 5. It goes back, but to an index that an earlier jump skipped, so the run goes on. The next jump back lands on a green mark, and the run ends.

<figure data-figure="mark-and-go"></figure>

Index 6 never runs, so its 8 is never added. The first example ends the other way, by leaving the arrays:

<figure data-figure="off-the-end"></figure>

Doing what the instructions say, one step at a time, is called simulation. Remembering where we have been is called a visited set. Here an array of marks does that job.

### Why it is correct

The loop does exactly what the question describes, and it checks both endings before an index runs. So no index adds its value twice. The loop must also finish: every pass marks a new index, and there are only `n` of them.

### Where near misses break

- **Only the far end is checked.** A jump can land before index 0. On `["jump", "add"]` with values `[-1, 5]` the answer is 0. Python reads index -1 as the last item, so this mistake returns 5.
- **Every jump back is taken for a repeat.** A jump back can land on an index that was skipped. In the fourth example this mistake stops at index 5 and returns 3, but the answer is 9.

### Cost

Each index runs at most once, and each pass takes constant work, so this is O(n) time. The marks take O(n) space.
