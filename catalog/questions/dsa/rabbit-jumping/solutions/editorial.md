## Mark the multiples of each factor

One rabbit is easy to count. With several, the same carrot can be landed on more than once, and it must count only once.

The simplest way is to take each carrot and ask every rabbit whether its factor divides that number. If none does, the carrot is left. This is correct, but 3,000 carrots and 3,000 rabbits make 9 million questions. Most of the answers are no.

### Why adding up fails

A rabbit with factor `a` eats `n / a` carrots, rounded down. So it is tempting to add up these counts and take the total away from `n`. The picture below tries that on 12 carrots with factors 2 and 3.

<figure data-figure="add-up"></figure>

The counts are right for each rabbit, but the total counts carrots 6 and 12 twice. A count can't tell us which carrots it includes. We need to remember the carrots themselves.

### One flag for each carrot

Keep one flag for each carrot, not eaten at first. Let each rabbit jump along the row and set the flag wherever it lands. Setting a flag twice leaves it as it was, so a shared carrot can't count twice.

The picture below runs this on the same carrots. Watch the bottom row when the second rabbit lands on 6 and 12.

<figure data-figure="landings"></figure>

At the end, one pass over the flags counts the carrots nobody ate. Marking multiples along a row of flags like this is known as a sieve.

### Rabbits that share a factor

Two rabbits with the same factor land on exactly the same carrots. The second one can't change any flag. So the code puts the factors in a set first, and each one jumps once.

The picture below has three rabbits on 12 carrots, with factors 5, 5 and 7. Each step is one whole rabbit.

<figure data-figure="same-factor"></figure>

### Why it's correct

A rabbit with factor `a` lands on the multiples of `a` up to `n`, and the inner loop visits exactly those. So a flag is set when at least one rabbit lands there, and never otherwise.

Two slips at the ends of the row change the answer:

- **Stopping before `n`.** Carrot `n` can be landed on too. With `n = 2` and factor 2, a loop that stops one short returns 2, but the answer is 1.
- **Counting flag 0.** The list has `n + 1` flags so that carrot `x` uses flag `x`. No carrot has number 0, so start the count at 1. With `n = 1` and factor 1, counting flag 0 returns 1, but the answer is 0.

### Cost

Factor `a` makes about `n / a` landings. Even if every factor from 1 to `n` is there, the landings add up to `n × (1 + 1/2 + 1/3 + ... + 1/n)`. That sum in brackets grows like `log n`. For 3,000 carrots it comes to 24,496 landings, not 9 million.

The set matters here. Without it, 3,000 rabbits with factor 1 would make all 9 million landings.

Building the set reads the `k` factors once. So the time is O(n log n + k). The flags take O(n) space, and the set holds at most `n` factors.
