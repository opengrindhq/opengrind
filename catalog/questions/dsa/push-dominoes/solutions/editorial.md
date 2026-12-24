## Simulate second by second

One push can topple a long run of dominoes, and two pushes can meet in the middle of a run. The hard part is knowing where each push stops.

The simplest way is to play it out. Each second, look at every standing domino. If it is pushed from exactly one side, it falls that way. If it is pushed from both sides, or from neither, it stays up. Stop after a second in which nothing falls.

The picture below plays the fourth example. Watch positions 0 and 4: both are still standing at the end, for different reasons.

<figure data-figure="seconds"></figure>

All the falls in one second must be judged by the line as it stood when that second began. That is why the code builds a new line, `after`, and leaves `state` alone. Writing into `state` directly lets a push race down the line in a single second. On `R....L` that gives `RRRR.L`, but the answer is `RRRLLL`.

This is correct, because it follows the rules exactly. But each second looks at the whole line, and a push moves only one domino a second. Take 100,000 dominoes with an `R` at the front, an `L` at the back and nothing else pushed. The falling lasts 49,999 seconds, so the code looks at about 5 billion dominoes. That is O(n²) time in the worst case, and O(n) space for the new line.

## Fill each stretch between two pushes

We don't need to watch the seconds pass. Look at a stretch of standing dominoes between two pushed ones. Any push from further away is stopped by the pushed domino at the end of the stretch. So only the two pushes at its ends can change it, and there are three cases:

- **Both point the same way.** One of them travels through the whole stretch, and every domino falls that way.
- **They point at each other,** `R` then `L`. They move at the same speed, so each knocks over half. With an odd number between them, both hit the middle domino in the same second, and it stays up.
- **They point apart,** `L` then `R`. Nothing enters the stretch, so it stays standing.

The dominoes before the first push and after the last one have only one end. We add an `L` in front of the line and an `R` behind it. Both face outwards, so they knock nothing over, but now every stretch has two ends. An extra item added so that the edges need no special case is called a sentinel.

Now walk along the line once, from each push to the next. The picture below does it on the same example. The added `L` takes position 0, so each domino sits one place further along than before.

<figure data-figure="stretches"></figure>

It ends on the same line that the simulation reached. The next picture has an even number of dominoes between the two pushes, so there is no middle one.

<figure data-figure="even-stretch"></figure>

The last case is a stretch at an end of the line. The picture below walks the third example, which starts and ends with standing dominoes. The added pushes point the same way as the real ones there, so both stretches fall.

<figure data-figure="ends"></figure>

### The tie

It is tempting to give each standing domino the direction of its nearest push. The picture below tries that on `R...L`.

<figure data-figure="nearest-push"></figure>

The middle domino has no single nearest push, so any direction we pick for it is wrong. The rule has a second fault: the nearest push may point away. In `L..R` nothing falls, yet this version answers `LLRR`.

In the stretch version, `half = gap // 2` takes care of the tie. Halving an odd `gap` rounds down, so the middle domino is never written and stays `.`.

### Cost

The walk passes each domino once, and fills each one at most once. That is O(n) time. The copy of the line that we fill in takes O(n) space.
