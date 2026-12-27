## Try every assignment

Any job can go to any worker, and a choice that looks fair now can turn out badly later.

A rule of thumb is tempting: give each job to the worker who has the least to do. The picture below tries it on `[3, 3, 2, 2, 2]` with two workers. Watch where the two 3s go.

<figure data-figure="least-loaded"></figure>

Keeping the totals close at every step split up the 3s, and they belonged together. Nothing in the first two steps warned us.

So try every way to share the jobs. For each job, try each worker in turn. Once every job is placed, note the largest total, and keep the smallest one seen. After each try, take the job back so the next worker can have it. Making a choice, going on, and then undoing it is called backtracking.

The picture below lays out every split of four jobs between two workers.

<figure data-figure="every-split"></figure>

It is correct, because no split is missed. But every job multiplies the number of splits by `k`. For 12 jobs and 6 workers that is 6¹², over 2 billion. Finding the largest total of each split takes k steps, so the time is O(kⁿ × k). The space is O(n), for the choices being tried at one moment.

## Prune and stop early

Most of those splits can be ruled out before they are finished. There are two reasons.

**A total never goes down.** Say the best split so far has a busiest total of 9. If a worker already has 9, more jobs can't bring that below 9. So every split that starts this way can go at once.

**Two workers with the same total are interchangeable.** Giving the next job to one or to the other leads to the same totals, with the names swapped. So try only one of them. At the start every worker has zero, so the first job needs only one try.

Give out the largest jobs first. Totals then grow quickly, so bad choices show early, while many splits still hang on them.

The picture below searches the same sixteen splits. Watch how many boxes get crossed out without being tried.

<figure data-figure="cut-branches"></figure>

Only four splits were ever finished. Leaving out hopeless choices like this is called pruning.

### Knowing when to stop

Sometimes the search can stop before every split is settled. No answer can be below the longest job, because somebody has to do it. No answer can be below the total time divided by `k`, rounded up, because all the work has to go somewhere. The larger of the two is a floor.

The picture below runs `[6, 1, 9]` with three workers. The search ends as soon as the best split reaches the floor.

<figure data-figure="floor"></figure>

The floor is not always the answer. For `[5, 5, 4, 4, 4]` and two workers it is 11, but the best split gives 12. There the search runs until every split is settled.

### Why it is correct

A split is skipped for one of three reasons. It can't beat the best so far, it has the same totals as one already tried, or the best has reached the floor. In each case, skipping it can't lose a better answer.

The skip compares totals within one choice only. Each call keeps its own set of totals tried. One set shared by the whole search would skip choices that were never tried, and `example-1` would return 22.

### Cost

The worst case is still O(kⁿ), and no simple formula says how much the pruning saves. With 12 random jobs, the search usually makes a few thousand calls or fewer. The recursion is n calls deep, and each call keeps up to k totals, so the space is O(n × k).
