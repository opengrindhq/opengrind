## Recount for every comparison

No single vote tells you where a team finishes. The rule compares two teams by how often each came first, then second, then third, and those numbers are spread over all the votes.

So take the rule at its word. Sort the teams with a comparison of your own. To compare two teams, go through every vote and count each team's first places, second places and so on. Read the two rows of counts from the left. The first difference decides. If there is none, the alphabet does.

The picture below runs this on the fourth example. Watch the comparisons listed at the bottom: how often is the same pair counted again?

<figure data-figure="recount"></figure>

It is correct, because each comparison follows the rule exactly. But seven comparisons counted fourteen rows for only four teams.

With `v` votes and `m` teams, one comparison takes O(v × m) time. A sort makes about m log m of them, so the total is O(m log m × v × m). Only the order and two rows are kept, which is O(m) space.

## Tally each position once, then sort

A team's row of counts never changes. So count every row once, before any comparing.

One pass over the votes is enough. A letter at some place in a vote adds one to that team's count for that place. In the picture below, watch the four counts that grow with each vote, one in each row.

<figure data-figure="tally"></figure>

`N` and `L` end with the same row, and those two tie with `G` on first places. The sort has to settle both kinds of tie.

A sort key can do it. A key is the value a sort compares in place of the item itself. Make it from the team's row, read from first place onwards, and then the letter. More votes should come first, but a sort puts small numbers first, so give every count a minus sign. The letter needs no change, since `L` already sorts before `N`.

Two such keys are compared part by part, and the first difference decides. That is the question's own rule. In the picture below, the green cells are the ones that decide.

<figure data-figure="key"></figure>

The answer is `RLNG`. Python can build this key directly. The C++, Java and JavaScript versions compare the two rows in a loop, which gives the same order.

### Why it is correct

After the pass, each row holds exactly how many votes put that team at each place. The key puts one team before another exactly when the rule does. No two teams share a letter, so no two keys are equal, and there is only one final order.

Three near misses each get one tie or direction wrong:

- **First places only.** On `["PQR", "QRP"]` this returns `PQR`. `P` and `Q` tie on first places, but `Q` has a second place and `P` has none, so the answer is `QPR`.
- **No letter in the key.** On `["BA", "AB"]` every count ties. Python then keeps the order of the first vote and returns `BA`, but the answer is `AB`.
- **Plain counts, then reversing the sort.** That fixes the counts but turns the alphabet round too. The same test returns `BA` again.

### Cost

The pass reads each letter of each vote once, which is O(v × m) time. The sort makes about m log m comparisons, and each reads up to `m` counts, so it adds O(m² log m). There are `m` rows of `m` counts, so the space is O(m²). With at most 26 teams, that is never more than 676 counts.
