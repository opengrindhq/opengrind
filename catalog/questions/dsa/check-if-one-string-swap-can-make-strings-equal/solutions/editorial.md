## Try every swap

One swap might make the strings equal, but we don't know which two positions to pick.

The plain way is to try them all. If the strings are already equal, return `true`. Otherwise swap each pair of positions in `s1` in turn, and compare the result with `s2`. The picture below does this for `listen` and `silent`. Watch how many pairs it takes to say no.

<figure data-figure="every-swap"></figure>

Swapping in `s1` alone is enough. If a swap in `s2` makes the strings equal, the same two positions swapped in `s1` do too.

A string of 100 letters has 4,950 pairs. Each result takes up to 100 steps to build and compare, so that is about half a million steps. In general it is O(n³) time, and O(n) space for the swapped copy. That is fast enough here, but almost all of those swaps never had a chance.

## Compare the positions that differ

A swap changes only the two positions it picks. So the positions where the strings differ tell us which swap to test, if any swap can work.

Walk both strings together and list each position that differs. The picture below does this for `cat` and `act`. Watch the small box at the last step.

<figure data-figure="crossing"></figure>

With two positions on the list, only one swap is worth testing. The letters must **cross over**: the `s1` letter at each position must be the `s2` letter at the other.

Counting to two is not enough. The strings `abcd` and `axcy` also differ at two positions, but their letters don't cross over. The test `not-crossed` catches a solution that only counts.

<figure data-figure="no-crossing"></figure>

Check both letters, not one. In `ab` and `ca` the `a` lands where it should, but the `b` doesn't.

A third difference is more than one swap can fix, so the walk stops there. The picture below shows it on `listen` and `silent`, where every swap failed before.

<figure data-figure="too-many"></figure>

### Why it's correct

Group all pairs of strings by how many positions differ.

- **None:** the strings are equal, and no swap is needed. A solution that asks for two differences gets `zzzz` and `zzzz` wrong.
- **One:** no swap can fix it. Swapping two different letters changes two positions, and swapping two equal letters changes none. Neither changes just one.
- **Two:** any swap but one leaves a listed position wrong. We test that one.
- **Three or more:** a swap changes at most two, so one stays wrong.

Every pair of strings falls into one of these groups, so no answer is missed.

### Cost

The walk compares each position at most once, and the last test looks at four letters. That is O(n) time. The list never holds more than two positions, so the extra space is O(1). For 100 letters, that is at most 100 positions compared instead of half a million steps.
