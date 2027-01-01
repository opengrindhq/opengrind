## Check every substring

A beautiful substring must pass two tests at once: equal counts, and a product that is a multiple of `k`. The simplest way is to try every substring.

Fix a start, then take in one letter at a time. Keep the number of vowels and of consonants as you go. After each letter, run both tests.

The picture below does this on `s = "eatb"` with `k = 2`. The grid has a cell for every substring: the row is its start, the column its end. Watch `at`: its counts are equal, but its product is 1, so it fails.

<figure data-figure="every-substring"></figure>

It is correct, because no substring is skipped. But 50,000 letters make about 1.25 billion substrings. That is O(n²) time and O(1) space, which is too slow.

## Running balance, and a remainder of the vowel count

### Equal counts

Read the string once, keeping a balance: plus one for a vowel, minus one for a consonant.

If the balance is the same at two points, the letters between them added nothing. So they hold as many vowels as consonants. Now the first test only compares two numbers.

### The product

When the counts are equal, the product is the vowel count times itself. For `k = 8`, the picture below tries the vowel counts 1 to 8.

<figure data-figure="which-counts"></figure>

Four works, and so do its multiples. The reason is in the prime factors: 8 is 2 × 2 × 2. Multiplying a number by itself doubles how often each prime appears in it. So the number needs the prime 2 at least twice, which makes it a multiple of 4.

The same holds for every `k`. Call the smallest number that works `root`. The product is a multiple of `k` exactly when the vowel count is a multiple of `root`. To find `root`, try 1, 2, 3 and so on. It is never above `k`, because `k × k` is a multiple of `k`.

So we also keep the vowel count so far, modulo `root`. If this remainder is the same at two points, the vowels between them are a multiple of `root`.

### One look per letter

A substring is beautiful exactly when its two ends have the same balance and the same remainder. Keep a table from each such pair to the number of times it came up. It starts with the pair `(0, 0)` once, for the point before any letter. For each letter:

1. Update the balance, the vowel count and its remainder.
2. Look up the pair, and add its count to the answer.
3. Count the pair in the table.

The picture below runs this on `s = "ouxyaa"` with `k = 4`, where `root` is 2. Watch for points at the same height. Green ones also share the remainder. Orange ones don't.

<figure data-figure="same-height"></figure>

Running totals like these are called prefix sums, and the table is a hash map.

### Why nothing is missed

Every substring has one end and one point just before it. When we reach that end, the earlier point is already in the table. So each beautiful substring is counted once, at its end.

Look up first, then store. The other way round, each point would match itself and count an empty substring.

### The trap: dividing by k

It is tempting to keep the vowel count modulo `k`. That asks for too much when `root` is smaller than `k`. The picture below makes this mistake on the same string, and all three beautiful substrings are missed.

<figure data-figure="modulo-k-trap"></figure>

### Cost

Finding `root` takes at most `k` tries. Each letter then costs one lookup and one update, which take constant time on average. So this is O(n + k) time. The table holds at most `n + 1` pairs, so it is O(n) space.
