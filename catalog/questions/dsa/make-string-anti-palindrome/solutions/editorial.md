## Try every arrangement in order

The letters want to be in alphabetical order, because that is the smallest string. But that puts equal letters side by side. In the middle of the string, side by side also means mirrored.

The simplest fix is to keep going. List the arrangements in alphabetical order and check each one. The first that works is the smallest, so there is nothing to compare.

The picture below does this for `bcabbacb`, the fourth example. Each arrangement is folded in half, so every column is one mirrored pair. Watch the front row as the tries go by.

<figure data-figure="arrangements"></figure>

It is correct, because no arrangement is skipped. But the number of arrangements grows like a factorial. When no answer exists, every one of them is tried. Each check reads the pairs, so this is O(n × n!) time and O(n) space. That is hopeless for 100,000 letters.

## Smallest first half, then fix the back

The front row never changed. It held the smallest half of the letters from the first try to the last. Only the back had to move, so we can build the back directly.

First, rule out the impossible. Each mirrored pair holds a letter at most once, and there are `n / 2` pairs. A letter that appears more often than that can't be placed, so we return `"-1"`.

Otherwise put the smallest half of the letters in the front, in order. Then fill the back from its first position, the one next to the middle. Each time, take the smallest letter left that differs from the one it faces. Taking the best allowed choice at each position is called a greedy algorithm.

The picture below runs this on the same letters. Watch what happens to the letter `b`, which is in both halves.

<figure data-figure="fill-back"></figure>

### Why it never gets stuck

Both halves come from one alphabetical list, cut in the middle. So at most one letter can be in both halves: the one at the cut. Call it `x`. No other letter can clash.

Filling starts at the pairs that have `x` in front, and each needs a larger letter. Say the back holds `r` copies of `x`, so it has `n / 2 - r` larger letters. The front holds at most `n / 2 - r` copies of `x`, because `x` appears at most `n / 2` times in all. So there are enough larger letters.

After that, every open pair has a smaller letter in front. Nothing left can clash, and the rest goes in alphabetical order.

### Why it is the smallest

The front is the smallest it could be, and it can always be completed. Then each back position, in reading order, takes the smallest letter it may hold. No string can be smaller at the first position where it differs.

The order of filling matters. On `aabbcc`, filling from the end of the string inward gives `aabccb`. The answer is `aabcbc`.

### The extra check in the code

The code also keeps a list, `must_go`, of letters that would run out of pairs if they waited. It is a safety check that holds for any front. With the smallest letters in front, the argument above shows that it never turns a letter down. You can leave it out in an interview if you can explain why.

### Cost

Sorting takes O(n log n) time. Each of the `n / 2` back positions looks at no more than 26 letters, and compares each with a short list. That is constant work, so the total is O(n log n). The two halves take O(n) space.
