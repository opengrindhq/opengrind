## Keep every monster

Each monster's rule is easy. The trouble is how many monsters there are: with `modulus = 50`, level 3 has 35, and level 10 has almost 40 billion.

The simplest way still shows how the levels work. Keep a list with the power of every monster in one level. Go through the list, and for each monster of power `p` add the powers from 0 to `(p * p + 1) % modulus - 1` to the next list. Add up how many were made as you go.

The picture below plays three levels with `modulus = 10`. The purple monster makes the green ones. Watch the monster of power 3, which makes none.

<figure data-figure="every-monster"></figure>

It is correct, because every monster is made once and counted once. But its time grows with the number of monsters, and its space with the largest level. For `levels = 10` and `modulus = 50` it runs out of memory.

## Count monsters per power

Look at the last list in that picture. It has four monsters of power 0. Each one will make exactly the same new monster, because power is all the rule looks at.

So there is no need to handle them one by one. Keep one count for each power: how many monsters of that power the level has. The powers are always below `modulus`, so `modulus` counts are enough.

To build the next level, take each power `p` once. Its monsters each make `(p * p + 1) % modulus` new ones, with powers from 0 up. So add the count of `p` to the next level's count for each of those powers.

The picture below runs this for four levels with `modulus = 10`. The purple box is the power being handled, and its count goes into every green box. Watch the last level: four monsters of power 0 are handled in one step.

<figure data-figure="counts"></figure>

This is dynamic programming: each level's counts are worked out only from the counts one level before.

### Why it is correct

Every new monster has exactly one maker, and that maker is in the count of exactly one power. So each new monster is added once. The total grows by the count times the number each one makes, which is how many monsters that power adds.

The counts are kept modulo `modulus`, and so is the total. Remainders add and multiply like the numbers themselves, so the final remainder is right.

These slips break it:

- **Leaving the modulus off the number made.** With `modulus = 4`, the first monster makes 5 mod 4 = 1 new one, not 5. Five powers don't even fit in four boxes. Stopping at the last box gives 0 for `levels = 3`, but the answer is 3.
- **Writing into the counts still being read.** Fill a second list. With one list, the old monster of power 2 stays in the new level and is counted again.
- **Returning only the last level.** The question asks for all levels together. For two levels with `modulus = 10`, that is 1 + 5 = 6, not 5.

### Cost

Call the number of levels `L` and the modulus `M`. Each new level looks at `M` powers, and each power adds to fewer than `M` boxes. So the time is O(L · M²), at most 22,500 additions here. Two lists of `M` counts are kept, so the space is O(M).
