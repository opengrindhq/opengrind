## Try the armor on every level

The armor works only once, so we must choose its level well. But before we choose, there is a smaller question. What start do we need when nothing softens the hits?

Levels only take health, they never give it back. So health is lowest after the last level. If it is above zero there, it was above zero all along. The picture below plays the first example without armor, `damage = [2, 7, 4, 3]`, from two starts.

<figure data-figure="one-left"></figure>

So the smallest start is the damage taken plus 1.

Now add the armor. The simplest way to choose its level is to try them all. Put the armor on one level, add up the damage that still gets through, and add 1. Then move the armor to the next level, and keep the smallest start. The next picture draws each point of damage as a box. Watch how many boxes the armor stops.

<figure data-figure="each-level"></figure>

It is correct, because it tries every choice. But it adds up the whole list again for each of the `n` levels. That is O(n²) time, about 10 billion additions for 100,000 levels, and O(n) space for the changed copy of the list. That is too slow.

## Total damage minus the armor's saving

Look at the starts in that table. Each is the same total, minus what the armor saved, plus 1. So the best level is simply the one where the armor saves the most.

On a hit of size `hit`, the armor saves `min(armor, hit)`. A bigger hit never makes that smaller. So the biggest hit is always a best place, and nothing else has to be tried. Choosing the best single spot like this, with no trial and error, is called a greedy choice.

That leaves two numbers to find: the total damage and the biggest hit. One pass finds both. Watch when the green boxes move.

<figure data-figure="one-pass"></figure>

The answer is `total - min(armor, biggest) + 1`.

### Why it's correct

Say the armor goes on any other level. That hit is at most `biggest`, so the armor saves at most `min(armor, biggest)` there. No choice saves more than ours, so none needs a smaller start.

Another level can save just as much. In the first example, armor 4 saves all 4 on the hit of 4 too. Both choices need a start of 13, so either one is fine.

### Ways to get it wrong

**Taking off the whole armor.** It is tempting to return `total - armor + 1`. But the armor can't stop more damage than the hit has. The picture below runs the correct pass on `damage = [2, 3]` with armor 5.

<figure data-figure="spare-armor"></figure>

Taking off all 5 gives 1, even when the result is kept from going below 1. The answer is 3.

**Forgetting the 1.** Returning `total - saved` leaves health at exactly zero after the last level. On the first example it gives 12, not 13.

### Cost

Each level takes one addition and one comparison, so this is O(n) time. Only the total and the biggest hit are kept, so it is O(1) space. The total is at most 100,000 × 10,000, which is one billion. That fits in a 32-bit integer.
