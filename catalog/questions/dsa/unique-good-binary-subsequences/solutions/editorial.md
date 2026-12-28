## Collect every good string

A bit that comes back is the hard part. In `01010` you can spell `10` in three ways, and it must count once.

The simplest way is to write down every good string and let a set drop the repeats. Every good string starts with a 1, except the single `0`. A string that starts with a 0 stays bad whatever comes after it. So we collect only strings that start with a 1, and count the single `0` apart.

For each bit of `binary`, put that bit on the end of every string so far. A 1 is also a string by itself. Keep the old strings too, because any bit can be left out.

The picture below runs this on the fourth example. Watch the bottom row: an orange string is one we had already.

<figure data-figure="collect"></figure>

The set ends with 7 strings. The single `0` makes 8.

This is correct, because every way to keep or delete bits is followed. But when 0 and 1 take turns, the set grows by more than half with each bit. After 40 bits of `1010...` it holds over 260 million strings, and the input can have 100,000 bits. In the worst case this takes O(2^n · n) time and space.

## Count by last bit, one pass

We only need how many strings there are, not the strings. A new bit makes as many strings as there were before, plus one when it is a 1. But some of those are repeats, and we must know how many.

Look at the orange strings again. When the second 1 arrived, the repeat was `1`. When the last 0 arrived, the repeat was `10`. Each is an old string that ends in the bit being added.

So sort the strings by their last bit. The picture below is the same run, with one row for the strings each bit makes. Watch what happens to the old row when its bit comes back.

<figure data-figure="last-bits"></figure>

The new row holds everything the old row held. So the old row can be thrown away, and nothing is lost or counted twice.

That leaves at most two rows, and we only need how many strings are in each. Keep one count for each bit. When a bit arrives, add up both counts, plus one if the bit is a 1. That total replaces the bit's old count.

<figure data-figure="counts"></figure>

Each count was worked out from the row above it. A method that builds each answer from smaller answers it has saved is called dynamic programming.

### Why nothing is missed or counted twice

Take any collected string that ends in 0. Remove that last 0. What is left starts with a 1 and could be spelled before the latest 0 arrived. So the total covers every such string, and each comes from a different shorter one. The same holds for strings that end in 1, except `1` itself. That is the extra one.

Two strings with different last bits can't be equal. So adding the two counts counts each string once.

The near-miss is adding the total to the old count. On `1111` that gives 1, 3, 7 and then 15. But only `1`, `11`, `111` and `1111` can be spelled, so the answer is 4.

The single `0` has its own slip. It counts once if the input has a zero, however many zeros there are. On `1` there is none, so adding it anyway returns 2 instead of 1.

### Cost

Each bit needs one addition or two, so this is O(n) time. Only three numbers are stored, so it is O(1) space.

The counts grow very fast, so take each new count modulo `10^9 + 7`, and the final sum once more. Only additions are used, so this never changes the result.
