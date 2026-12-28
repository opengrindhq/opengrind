## Best palindrome per set of positions

Finding one long palindrome is not the hard part. The two palindromes compete for the same letters, and they can be woven through each other.

A quick idea is to cut the string once and take the longest palindrome on each side. The picture below tries every cut of `aba`. Compare each product with the last row.

<figure data-figure="one-cut"></figure>

The best choice wraps one palindrome around the other, so no cut can part them. Position by position, we have to decide who gets each letter.

### Try every way to share out the letters

Each position goes to the first palindrome, the second, or neither. That is `3^n` ways, or 531,441 for 12 letters. For each way, read both picks and check them.

This never misses the answer, but it repeats itself. The first palindrome's positions are read again for every choice the second one makes.

### Read each set of positions once

Look at one palindrome alone. All that matters is which positions it may use, and 12 positions make only `2^12` = 4,096 sets. So work out the longest palindrome inside each set once, and keep the number.

First, read the letters of every set forward and backward. The picture below does this for `aab`, the fourth example.

<figure data-figure="read-sets"></figure>

The red rows are not palindromes as a whole, yet each has a shorter one inside. To find it, compare the set with the same set minus one position. Do that for position 0 across all sets, then for position 1, and so on.

Watch set 7 in the picture below. Its number climbs from 0 to 1 to 2 as the passes go by.

<figure data-figure="pass-on"></figure>

Now choose any set for the first palindrome. The second may use exactly the positions left over, and that is a set we have already solved. Multiply the two numbers.

<figure data-figure="pair-sets"></figure>

### One number for each set

The set numbers in the pictures are not arbitrary. Position 0 counts 1, position 1 counts 2, position 2 counts 4, and so on. Set 5 is 1 + 4, so it holds positions 0 and 2.

A number used this way is a bitmask. Removing position `i` is `bigger ^ (1 << i)`, and the positions left over are `full ^ first`. Keeping a best answer for every bitmask is called bitmask dynamic programming.

### Why nothing is missed

Take the best pair of palindromes. The first one's positions are one of the sets we try, and its number is at least that palindrome's length. The second palindrome lies inside the leftover set, so that number is large enough too.

The product is never too large either. Each number belongs to a real palindrome, and the two sets share no position.

After the pass for position `i`, each set has seen every set made by dropping any of positions 0 to `i`. After the last pass, that is every set inside it. So each number is the longest palindrome in there.

The passes matter because the answer may leave letters unused. In `abacabad` the best product is 12, and `d` goes to neither palindrome. Without the passes, the code finds only 7 there.

Taking the longest palindrome first fails on the same string. `abacaba` uses seven letters and leaves only `d`, for a product of 7.

### Cost

Reading the letters of every set takes O(n · 2^n) time. The `n` passes over all sets cost the same, and the pairing takes one look at each set. For 12 letters, that is about 100,000 small steps. The list holds one number for each set, so the space is O(2^n).
