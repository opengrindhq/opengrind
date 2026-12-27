## Count by last face and run length

One sequence is easy to judge: look for a run that is too long. But there are 6^n sequences of `n` rolls. Thirty rolls already make more than 10^23, so we can't write them out. We have to count them without listing them.

Build a sequence one roll at a time. Before each roll, ask what decides which faces are allowed. The picture below uses the last example, where face 1 may come up once in a row and face 2 twice. It takes four starts of two rolls and tries every third roll.

<figure data-figure="next-roll"></figure>

The third roll never asks for the whole start. It asks two things:

- **Which face came last?**
- **How many times in a row has it just come up?**

Two sequences with the same two answers can go on in exactly the same ways. So we keep one count for each pair of answers, and forget the sequences themselves.

Now take one new roll that shows face `f`. It can come about in two ways:

- **After any other face.** This starts a new run of one. Take all the sequences so far, and subtract those that end in `f`.
- **After `f` itself.** The run gets one longer. Each count moves one box to the right, unless its run is already at the limit.

The picture below does this for the last example, one face a step. Rows are faces and columns are run lengths. Blue marks the first way and green the second. At roll 3, watch face 2. The crossed-out 1 can't show another 2, but it is still blue when the other faces take their turn.

<figure data-figure="roll-table"></figure>

After three rolls, faces 1 and 4 hold 29 each, faces 2 and 5 hold 33, and faces 3 and 6 hold 34. They add up to 192. This is dynamic programming: each roll's counts are worked out only from the roll before.

### Why it is correct

Take the last roll off an allowed sequence. What is left is an allowed sequence, one roll shorter, and it was counted in exactly one box. From that box, the last roll leads to exactly one new box. So nothing is missed or counted twice.

Four slips break it:

- **Letting a new run follow the same face.** With every limit at 1 and three rolls, forgetting the subtraction gives 216. The answer is 150.
- **Throwing away sequences at their limit.** They can't repeat their last face, but five other faces can still follow. With every limit at 1, this slip returns 0 for two or more rolls.
- **One box too many.** A limit of 2 means runs of one and two, not three.
- **Writing over counts still being read.** Fill a new table for each roll. Otherwise a run started in this roll grows in the same roll.

The counts get huge, so take the remainder modulo 10^9 + 7 as you go. After that, the total can be smaller than the count we subtract from it. In C++, Java and JavaScript the result is then negative, so add the modulus back.

### Cost

Each roll fills at most 6 × 15 boxes and reads each old one a fixed number of times. So the time is O(n · 6 · 15). That is about 450,000 boxes for 5,000 rolls. Only two tables are kept, so the space is O(6 · 15).
