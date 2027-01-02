## Write out every sequence

There are far too many valid sequences of 10,000 rolls to list, so we have to count them another way. To see how, list a few short ones first.

Take each first roll in turn, and build its sequences one roll at a time. Before adding a roll, check it against the last two rolls:

- It can't match either of them, because equal rolls must be at least three positions apart.
- It can't share a factor with the last one.

Any roll further back is already three positions away, so it can't clash.

The picture below writes out every sequence of three rolls, one first roll per row. Watch for the three blue ones.

<figure data-figure="written-out"></figure>

The list is right, because every allowed face is tried every time. But it nearly triples with each roll. Twelve rolls already make 742,408 sequences. That is O(6^n) time and O(6^n) space at most, which is hopeless for 10,000 rolls.

## Track the last two rolls

The blue sequences 132, 432 and 532 end with the same two rolls. So exactly the same faces can follow each of them, now and forever. We don't need the three sequences, only the number 3.

So keep one count for each pair of last two rolls. That is 36 boxes, however long the sequences get.

Now add a roll. Say a sequence ends `x, y` and the new roll is `w`. The new ending is `y, w`, so `x` drops out of sight. Its box must count every sequence that ended in `y`, except those where `x` was `w`.

That is one subtraction. Add up the counts for everything that ended in `y`, then take away the box for `w, y`. If `w` can't follow `y`, the box stays 0.

The picture below goes from two rolls to three. Each step takes one blue column of the top grid and fills the same row of the bottom grid. The orange box is the part left out of the purple one.

<figure data-figure="add-a-roll"></figure>

The boxes of the bottom grid add up to 66, the same 66 sequences we wrote out before. More rolls just repeat the step. The next picture goes on to five rolls and follows a single box.

<figure data-figure="roll-by-roll"></figure>

Keeping a count for each recent situation, and moving all the counts forward together, is called dynamic programming.

### Why nothing is missed

Every sequence has exactly one pair of last two rolls, so it sits in exactly one box. Those two rolls decide everything the rules ask about the next one. So each valid longer sequence is counted once, and no invalid one gets in.

One roll of memory is not enough. Checking only the roll just before lets 1, 2, 1 through. For seven rolls that gives 20,082 instead of 4,136.

Two details are easy to miss:

- A single roll has no pair, so `n = 1` returns 6 directly.
- The counts are kept modulo 1,000,000,007, so a subtraction can go below zero. In C++, Java and JavaScript, add the modulus back.

### Cost

Each roll fills 36 boxes, and that never changes with `n`. So the time is O(n). Only two grids of counts are kept, so the space is O(1).
