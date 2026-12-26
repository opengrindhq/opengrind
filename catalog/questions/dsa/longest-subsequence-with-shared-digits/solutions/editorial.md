## Compare every pair

Each number you keep limits the next one, and you can't yet see which numbers are coming.

Call a list of kept numbers a chain when every two neighbours in it share a digit. The tempting plan is to keep every number that fits the last one kept. The picture below runs it on `[21, 13, 2, 24]`. Watch what keeping the 13 costs.

<figure data-figure="greedy"></figure>

It keeps 2 numbers, but skipping the 13 gives a chain of 3. So we can't commit to one chain as we go.

Instead, notice that every chain ends at some number. For each position `i`, work out the longest chain that ends exactly there, and call it `best[i]`. Alone, a number is a chain of 1. Otherwise some earlier number that shares a digit comes right before it. So `best[i]` is one more than the largest `best[j]` among those earlier numbers.

In the picture below, watch the 51. It first follows 12, then finds a longer chain to follow at 25.

<figure data-figure="every-pair"></figure>

The answer is the largest `best`, wherever it sits.

### Cost

Every number is compared with every number before it. For 100,000 numbers that is about 5 billion pairs, or O(n²) time. The space is O(n), for `best` and the digits of each number. That is too slow.

## Read each number once

Look at the 51 again. It has only two digits, so an earlier number can come right before it only through a 5 or a 1. Of all the chains that end in a number with a 5, only the longest is any use to it.

**So one slot for each digit is enough: the longest chain so far that ends in a number containing that digit.** That is ten slots, however long the list is. They replace the look back at every earlier number.

When a number arrives, read the slots of its own digits. Take the largest and add one. Then write that length into the same slots.

In the picture below, watch the green slots. They are the only ones a step reads.

<figure data-figure="one-pass"></figure>

Building each answer from the stored answers to smaller questions is called dynamic programming.

### Why nothing is missed

Take the longest chain that ends at the new number. The number just before it shares some digit with the new one. That earlier number wrote its length into that digit's slot, and a slot never shrinks. So the length we make is never too short. It is never too long either, because each slot counts a real chain.

### The traps

- **Matching last digits only.** 12 and 21 share both digits, but end differently. That idea gives 1 on `[12, 21]`, not 2.
- **Writing a slot before all are read.** Take 11, which holds the same digit twice. Its second 1 would read the slot its first 1 just wrote. `[11, 22, 33, 44]` then gives 2, not 1.
- **Forgetting that 0 is a digit.** `[1000, 2000, 3000]` is a chain of 3 through its zeros.
- **Returning the last length made.** In the first example that is 1, for the 8. The answer is the largest length, 3.

### Cost

A number up to 10⁹ has at most 10 digits, so each one takes a small, fixed amount of work. The time is O(n). The space is O(1): ten slots, whatever the length of the list.
