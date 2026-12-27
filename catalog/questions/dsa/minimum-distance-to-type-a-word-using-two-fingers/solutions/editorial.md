## Try both fingers at every letter

At each letter you choose which finger types it. The closest finger looks like the right pick, but it can be a trap.

Take `FISH`. After F, the other finger can land on I for free. But then S is 4 away from I and 8 away from F, and the total comes to 7. It is cheaper to move the finger on F to I, for 4. The free finger then takes S for nothing, and I to H costs 1. The total is 5.

So no choice is safe on its own, and we try both. One finger rests on the letter just typed, and the other rests somewhere else. Either it moves to the next letter, or the other one does. The finger that doesn't move stays where it is. Add each move to the cheapest cost of the letters after it, and keep the smaller sum.

The picture below runs this on `FISH`. Each box names the two resting keys, and each line says which finger moves and how far. Watch how a box is worked out from the two boxes under it. Then look for two boxes with the same keys.

<figure data-figure="choices"></figure>

This is correct, because every way to share the letters between the fingers is tried. But each letter doubles the boxes. A word of `n` letters takes O(2^n) time, and O(n) space for the calls in progress. That is far too slow for 300 letters.

## Cheapest finish for each pair of resting keys

Fingers on S and I, with H to type, cost 1 from there. It makes no difference how they got there. So each pair of resting keys needs only one answer for each letter of the word.

There are few pairs. A finger rests on one of 26 keys, or is still free, so each finger has 27 places. We can keep the answers in a table called `best`. `best[last][other]` is the least the letters left cost, with one finger on `last` and the other on `other`.

Each answer needs only answers for one letter later. So start after the last letter, where nothing is left to pay, and work backwards. This is dynamic programming.

In the picture below, each row is one letter further back. The blue pair of numbers moves the finger that just typed. The orange pair moves the other finger. Notice how the two pairs cross: when the other finger moves, the one that just typed becomes the one left waiting.

<figure data-figure="table"></figure>

The code fills all 27 × 27 pairs for every letter. The picture shows only the boxes that `FISH` can reach. The tree had six boxes under its top one, and two of them were the same. Here that pair is one box.

### Why it's correct

Each box weighs the only two choices there are, and the row it reads is already final. So by the first letter, every way to type the word has been counted.

After the other finger moves, read `best[c][last]`, not `best[c][other]`. The finger left behind is on `last`. Mixing them up returns 0 on `ZAB`, but the answer is 1.

A free finger is place 26, and its distance to any key is 0. The answer is `best` with one finger on the first letter and the other free. Don't put the second finger on the second letter at the start. On `ABZ` that costs 4, but moving A to B and saving the free finger for Z costs 1.

### Cost

Each letter fills 27 × 27 boxes, which is 729 and never grows. So the time is O(n) for a word of `n` letters. Only the table for the next letter is kept, so the space is O(1).
