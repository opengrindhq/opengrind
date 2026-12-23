## Rescan every project each round

The project that pays the most may need more cash than you have. A smaller one has to come first and earn the way there. So which one do you do now?

Start with the simplest rule. Each round, read every unfinished project. Among those the cash covers, take the one that pays the most. Add its profit to the cash, and repeat up to `k` times.

The picture below runs this on the fourth example, with `k = 4` and 1 in cash. Watch the grid fill up.

<figure data-figure="rescan"></figure>

If no unfinished project is covered, stop early. The cash can't change any more, so waiting won't help.

The rule gives the right answer; the next part shows why. But every round reads all `n` projects again. That is O(k × n) time, and O(n) space to remember which ones are finished. With 100,000 of each, it is 10 billion reads.

## Sort by capital, keep affordable profits in a max-heap

Finishing a project never takes cash away. So a project you can start now, you can start in every later round too. In the picture below, the blue area is what the cash covers. Watch it grow and never shrink.

<figure data-figure="reach"></figure>

So there is no need to check a project again once it is covered. Two things remain:

- **Which projects are newly covered?** Sort the projects by the cash they need. The new ones are always the next in line.
- **Which covered project pays the most?** Keep their profits in a **max-heap**, also called a priority queue. It hands over its largest item and takes in new ones, both in O(log n) time.

Each round has two moves. First, push every project the cash now covers. Then pop the largest profit and add it to the cash. If the heap is empty, stop.

<figure data-figure="heap-walk"></figure>

### Why the largest profit is safe

Taking the best option now, and never undoing it, is called a greedy choice. It needs a reason.

Take any other plan. Suppose the project that pays the most right now is not its first pick. If the plan does that project later, move it to the front. If the plan never does it, swap it in for the first pick. Either way, the cash before every later project is at least as high as it was. So each one can still start, and the plan ends with at least as much cash.

### Where it goes wrong

Walking once through the projects, largest profit first, looks similar. But a project skipped early is never looked at again, even when the cash later covers it. The picture below shows that on the same example.

<figure data-figure="skipped-for-good"></figure>

- **Filling the heap only once.** On `k = 2, w = 1, profits = [2, 9], capital = [1, 3]`, that returns 3. The first project unlocks the second, so the answer is 12. Push new projects in every round.
- **Popping an empty heap.** On `k = 3, w = 0, profits = [4, 9], capital = [1, 2]`, nothing can start. Stop and return 0.
- **Using `<` for the cash check.** A project that needs exactly the cash you hold can start.

### Cost

Sorting takes O(n log n) time. Each project is pushed at most once, which adds O(n log n). There are at most `k` pops, for O(k log n). The total is O(n log n + k log n) time. The sorted projects and the heap take O(n) space.
