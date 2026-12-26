## Find the best remaining score for each place

A score alone doesn't tell you its label. A score of 6 could be first or last. It depends on how many others are higher.

The simplest way fills one place at a time. For first place, look at every score and take the highest. That athlete gets their label and sits out. For second place, look again at everyone left, and so on.

The picture below runs this on the second example. Each step colours one row: orange scores were looked at and passed over, and the green one takes the place. Watch the orange pile up in the same columns.

<figure data-figure="rounds"></figure>

It is correct. Everyone higher has already been placed, so the highest score left must be next.

But a low score is looked at in round after round. With `n` athletes the rounds look at `n`, then `n - 1`, then `n - 2` scores, about `n² / 2` in all. For 10,000 athletes that is about 50 million looks. The time is O(n²). The list of athletes still without a label and the answer take O(n) space.

## Order the athletes by score, then label them in that order

An athlete's place is one more than the number of higher scores. If the scores stood in order, highest first, that number would be easy to read. It is how many scores come before this one.

So sort once, from highest to lowest. But the answer must follow the input order, and sorting the scores alone loses track of whose score each one was. So sort the athletes' indices instead, comparing them by score.

Then walk the sorted indices. The first is place 1, the second is place 2, and so on. Write each label into the answer at that athlete's own index.

The picture below runs this on the same example. The current athlete is green in both rows, and every higher score is blue. Count the blue scores and add one: that is the place.

<figure data-figure="in-order"></figure>

### Why it's correct

All scores are different, so the scores before an athlete in the order are exactly the higher ones. That makes the position, counted from 1, the place. Every index appears once in the order, so every entry of the answer is written once.

### Two easy mistakes

Positions in code count from 0, but places count from 1. On `score = [10, 40, 20, 30]`, the athlete with 10 sits at position 3 and must get `"4"`, not `"3"`.

The other mistake is writing the labels in sorted order. On `score = [2, 6, 4]` that gives gold to the athlete with 2, just because they are first in the input. The label belongs at the index that came with the score.

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each athlete, so sorting decides the total: O(n log n). The sorted indices and the answer hold one entry for each athlete, so the space is O(n).
