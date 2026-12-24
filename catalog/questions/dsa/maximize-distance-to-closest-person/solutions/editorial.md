## Check every empty seat against every person

An empty seat may have a person on its left, one on its right, or both. Only the nearest one counts, and we don't know which seat has the farthest nearest person.

The simplest way is to score them all. For each empty seat, scan the whole row for its nearest person. That distance is the seat's score. Keep the largest score.

The picture below does this for a row of nine seats. Each step scores one seat, and the arrow points to its nearest person.

<figure data-figure="every-seat"></figure>

No empty seat is skipped, so the answer is right. But every empty seat scans the whole row. With 20,000 seats that can reach 400 million checks. The time is O(n²), and the space is O(1).

Look at the finished scores between seats 3 and 7: 1, 2, 1. They climb to the middle and fall again. That shape is the way out.

## Look at the people and the gaps between them

The people split the row into runs of empty seats. If we know the best seat of each run, the others need no score.

Take a run between two people. Moving right takes you farther from the left person and nearer to the right one. The two distances always add up to the gap, which is the distance between the two people. The picture below shows this for one run.

<figure data-figure="halfway"></figure>

The score is the smaller of the two distances. Two numbers that add up to `gap` can't both be more than half of it. So no score beats `gap // 2`, which is half the gap, rounded down. The seat halfway along reaches it.

The two ends of the row are different. A run there has one person beside it, so the best seat is the one at the end of the row. Before the first person, its score is that person's position. After the last person, it is `n - 1 - last`, where `last` is that person's position.

The picture below settles the same row. Watch the lower row: brute force scored six seats, and here only two need a score. The first run and the middle one both have three empty seats, but the first scores more.

<figure data-figure="runs"></figure>

### Why nothing is missed

Every empty seat lies in one run: before the first person, after the last, or between two neighbours. We take the best score of each run, so the largest of them is the answer. When two people sit side by side, their gap is 1. Half of that rounds down to 0, so it can't change the answer.

Two slips are common. The first is to look only between people. On `[0, 0, 0, 1]` there is no such run, and that code returns 0. The answer is 3.

The second is to halve the number of empty seats and not the gap. In `[1, 0, 0, 0, 1]` there are three empty seats, and half of 3 rounds down to 1. But the gap is 4, and the middle seat is 2 away from both people.

### Cost

One pass finds the people, and a second visits each gap once. That is O(n) time. The list of people takes O(n) space.

You can drop the list. Walk the row once and remember only the first person and the latest one. Each new person closes a gap with the latest. The time is the same, and the space is O(1).
