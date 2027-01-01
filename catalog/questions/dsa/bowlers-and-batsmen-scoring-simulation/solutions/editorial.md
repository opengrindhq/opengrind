## Fill a full scorecard, then count

The hard part here isn't a clever trick. It is settling every delivery by the right rule, and keeping each batsman's numbers apart.

Start with one delivery. It needs two powers and nothing else: not the other bowlers, and not what happened before. So we can settle each one on its own and write the result on a card, one row for each batsman.

The order of the rules matters. A batsman at least double the bowler is also higher than the bowler, so he passes the test for a six and the test for one run. Checking the six first gives him the 6 runs he earned.

The picture below fills the card for two batsmen and four bowlers. Watch the rules under the card: each step starts at the top and stops at the first rule that holds.

<figure data-figure="scorecard"></figure>

Once the card is full, each row holds all we need for one batsman. Count the sixes, ones, dots and outs in the row. The runs are 6 for each six plus 1 for each one.

<figure data-figure="count-rows"></figure>

With `M` bowlers and `N` batsmen there are `M * N` deliveries. Each is settled once and then counted, so this takes O(M * N) time. The card also takes O(M * N) space: for 1,000 of each, that is a million cells.

## Count each delivery as it is scored

Look at what we read from the card. We never ask which bowler gave the six, only how many there were. So a delivery can be counted the moment it is settled, and then forgotten.

Keep three counts for one batsman: runs, dots and outs. Each delivery adds to exactly one of them. After his last bowler, work out the average and add his list to the answer. Then start again at 0 for the next batsman.

The picture below goes through the same deliveries. Watch the three counts: one of them changes at each step, and all three start again when the second batsman comes in.

<figure data-figure="running-counts"></figure>

### Why it's correct

Every batsman meets every bowler once, so no delivery is missed or counted twice. Each delivery matches exactly one rule, because we stop at the first that holds. So the counts are the ones the full card would give.

Three details break a near miss:

- **Exactly double counts.** Batsman 6 against bowler 3 is a six. Using `>` instead of `>=` gives one run, and the test `exact-double-six` catches it.
- **No outs means no division.** In the first example neither batsman is ever out, so the average has to be set to 0.
- **The average rounds down.** In the picture, 7 runs over 2 outs gives 3, not 3.5 and not 4.

### Cost

Each of the `M * N` deliveries takes constant work, so the time is O(M * N). That is at most a million deliveries, which fits the limit easily. Besides the answer we keep three counts, so the extra space is O(1).

The time can come down too. If the bowlers are sorted once, two cut-offs split them for each batsman: those he hits for six, and those who get him out. Binary search finds each cut-off, and a third for one run against a dot. That is worth it only when both lists are far longer than here.
