## Join every pair of words

Any word may pair with any other, in either order. Nothing about a word on its own says who its partner is.

The simplest way is to try them all. Take every ordered pair of different words, join them, and read the result from both ends.

The picture below walks the fourth example, `words = ["abb", "ba", "ab", "a"]`. The grid has a cell for every ordered pair: the row is the first word, the column the second. Each step settles one row.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But 5,000 words make about 25 million ordered pairs. Each one joins and reads up to 600 letters. For `n` words of up to `m` letters, that is O(n² · m) time. The joined text takes O(m) space, besides the answer.

Nearly all of those joins fail. We want each word to say which partner it needs.

## Cut each word and look up the other half

Take a pair that works, and compare it from the two ends inward. The shorter word is used up first. So it must be one end of the longer word, read backwards. The picture below shows it on "abb" and "ba".

<figure data-figure="middle"></figure>

So the longer word is made of two parts: one that mirrors the partner, and one that reads the same both ways. That lets a word spell its own partners. Cut it into a left and a right part, at every place, and ask two questions:

1. Does the right part read the same both ways? Then the left part backwards, placed after the word, makes a pair.
2. Does the left part read the same both ways? Then the right part backwards, placed before the word, makes a pair.

To find a partner by its spelling, keep a table from each word to its position. This is a hash map, and it finds a word without comparing it with the others.

The picture below makes every cut on the same words. Matching colours are mirror images, and a crossed-out partner can't work. Watch the grid: only the pairs that work are ever touched.

<figure data-figure="cuts"></figure>

### Why nothing is missed

Every pair has a longer word, or two equally long ones. One cut of that word leaves exactly the shorter word's mirror image on one side. We try every cut, including the two at the ends, so we reach it.

Nothing wrong gets in either. A found pair is a part, a middle that reads the same both ways, and the part's mirror image.

Three slips break it:

- **Asking only the first question.** The longer word may come second. On `["a", "abaa"]` the pair is found only from the left part "aba" of the second word.
- **Skipping the empty part or the empty word.** On `["", "k"]` both orders work, and "k" finds them at its two end cuts.
- **Forgetting to compare positions.** A word such as "aba" finds itself, as "a" does in the picture. A word can't be its own partner.

Two equally long words each find the same pair, as "ba" and "ab" do. Keep the pairs in a set, so each is returned once.

### Cost

A word of `m` letters has `m + 1` cuts. Each cut copies, reverses and compares up to `m` letters, and so do its lookups. That is O(m²) for a word and O(n · m²) in all. With 5,000 short words, this replaces 25 million joins with a few cuts for each word.

The table holds every word, which is O(n · m) space. Each cut adds at most two pairs, so the set of pairs stays within that too.
