## Check each letter against the rest

When you read a letter, you can't tell yet if it repeats. Its second copy may be at the far end of the string.

The simplest way is to go and look. Take the positions from the front. For each one, check all the letters after it for a copy. Stop at the first position that has one, and return its letter. If no position has one, return `%`.

The picture below runs this on the second example, `qwerty`, where nothing repeats. Watch how many letters each position has to check.

<figure data-figure="check-ahead"></figure>

It is correct. We go from the front, so the first position with a later copy holds the earliest first copy.

This looks slow for 10,000 letters, but it isn't. Every letter crossed out on the way is different, and there are only 26. So at most 26 positions are tried, each checking up to 10,000 letters: O(26 · n) time. With no limit on the alphabet, it would be O(n²). The code copies the rest of the string each time, so the space is O(n).

## Read twice, then choose

It is tempting to read the string only once: keep the letters seen, and stop at the first one seen before. The picture below runs it on the first example, `dzcczd`, and it goes wrong.

<figure data-figure="seen-twice"></figure>

It found the earliest second copy. The question asks for the earliest first copy.

So two facts matter. Whether a letter repeats depends on the whole string. Which repeated letter wins depends only on where it starts. Settle the first fact for every letter, and then the second is easy:

1. Read `s` once and keep a count for each different letter.
2. Read `s` again from the front. Return the first letter whose count is 2 or more.
3. If the second read reaches the end, return `%`.

The picture below runs both reads on `xhijkhzk`. Watch what happens when the second `h` arrives.

<figure data-figure="count-once"></figure>

Keeping one count for each kind of item is called frequency counting.

### Why it is correct

After the first read, a count of 2 or more means the letter repeats, and a count of 1 means it doesn't. The second read stops at the first position whose letter repeats. Every position before it was ruled out, so no repeated letter starts earlier.

### The traps

- **Stopping at the first second copy.** In `wxyzyw`, the second `y` comes before the second `w`. The answer is still `w`, because it starts first.
- **Checking only neighbours.** In `abab`, no two equal letters touch, yet `a` repeats.
- **Going along the counts instead of the string.** With 26 counts in alphabet order, `dzcczd` gives `c`. The answer is `d`.
- **Reading the first letter of an empty string.** There is none. Both loops simply don't run, and the answer is `%`.

### Cost

Each read looks at every letter at most once, so the time is O(n). That is at most 20,000 letters read, against up to 260,000 checked the first way. There are at most 26 counts however long the string is, so the space is O(1).
