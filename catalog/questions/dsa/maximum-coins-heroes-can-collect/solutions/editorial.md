## Scan every monster for each hero

The monsters a hero can beat may be anywhere in the list, and each hero beats a different group. So the plain way is to check every monster again for every hero, and add up the coins of the ones it beats.

The picture below does this for the first example. Watch each row start again from the first monster.

<figure data-figure="every-monster"></figure>

It is correct because every hero is compared with every monster. A monster that is too strong tells us nothing about the next one, so the scan can't stop early.

That is O(h · m) time for `h` heroes and `m` monsters, and O(1) extra space. With 100,000 of each, it is 10 billion looks, which is too slow.

## Sort the monsters, add up once

What would tell us something about the next monster? Order. The picture below shows the monsters of the fourth example as given, then from weakest to strongest. Watch where the green ones sit.

<figure data-figure="front-part"></figure>

In order of power, the monsters a hero beats are always one front part. When one monster is too strong, every monster after it is at least as strong. So each answer is the coins of the `k` weakest monsters, for some `k`.

There are only `m + 1` front parts, from no monsters to all of them. Add up the coins of each one once, before looking at any hero. These running totals are called prefix sums.

<figure data-figure="front-totals"></figure>

Now a hero only has to find its `k`, the number of monsters it beats. Test the middle monster.

- If its power is at most the hero's, it is beaten, and so is everything before it.
- If its power is greater, it is too strong, and so is everything after it.

Either way, about half of the possible values of `k` are gone. Repeating this until one is left is called binary search.

<figure data-figure="search"></figure>

### Why it's correct

The hero always beats the first `lo` monsters, and never one from index `hi` on. Each look keeps both true and brings `lo` and `hi` closer. When they meet, the hero beats exactly `lo` monsters, and box `lo` holds their coins. For hero 1 they meet at 0, so the answer is 0.

### Four traps

**Equal power.** A hero beats a monster of its own power, so the test is `<=`. On `equal-power`, hero 4 meets a monster of power 4 holding 5 coins. Using `<` returns 0 instead of 5.

**Coins left behind.** Sort each monster together with its coins. On `example-1`, sorting only the powers gives hero 5 a total of 10 instead of 12.

**The order of the answers.** Sort the monsters, never the heroes. On `example-1`, answering sorted heroes returns 0, 12, 18 instead of 12, 0, 18.

**Starting `hi` too low.** All `m` monsters may be beaten, so `hi` starts at `m`, not at `m - 1`. On `example-1`, the lower start gives hero 10 a total of 12 instead of 18.

### Cost

Sorting takes O(m log m) time, and the running totals take O(m). Each hero takes O(log m), at most 17 looks for 100,000 monsters. The total is O((m + h) log m) time. The sorted monsters and the running totals take O(m) space.
