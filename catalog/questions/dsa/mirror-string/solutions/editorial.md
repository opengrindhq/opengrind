## Write the reflection out

A mirror does two things to a string at once, and it is easy to check one and forget the other. So start by writing the reflection down.

- It reverses the order. The last letter comes first.
- It mirrors each letter. Eleven letters, such as `A` and `M`, look the same. The others, such as `B`, stop being letters.

Read `s` from its last letter to its first. If a letter has no mirror image, return `false` at once. Otherwise write down its image, which is the same letter. At the end, compare what you wrote with `s`.

The picture below does this for `HOXA`. Watch where each letter lands: the last one comes first.

<figure data-figure="write-it-out"></figure>

This is correct, because it does exactly what the question describes. It reads each letter once, so it takes O(n) time. The reflection is as long as `s`, so it needs O(n) space.

That copy is the only waste. We write each letter down only to look at it once more.

## Compare pairs from both ends

We already know where each letter lands: in the opposite place, unchanged. So the first letter must equal the last one, the second must equal the second to last, and so on.

That means we can compare right away and write nothing. Put `left` on the first letter and `right` on the last. Check that the letter at `left` is a mirror letter, and that it equals the letter at `right`. Then move both inward. Walking in from both ends like this is called two pointers.

The picture below runs it on `MAXAM`. Watch the green places grow from both ends.

<figure data-figure="pair-ends"></figure>

If a pair differs, we can stop. That place in the reflection is wrong, and no later pair changes it. The picture below changes one letter, to `MAXOM`. Every letter still looks the same in a mirror, but `A` lands on `O`.

<figure data-figure="inner-differs"></figure>

### Why it's correct

Every letter lands in one known place, so the reflection equals `s` exactly when every place agrees. One check covers both places of a pair. When the two letters are equal and one is a mirror letter, so is the other.

### Two traps

**Reading the same backwards is not enough.** Such a string is called a palindrome. `XYZYX` is one, but `Z` has no mirror image. The picture below shows the check catching it.

<figure data-figure="middle-fails"></figure>

**The middle letter needs a check too.** With an odd number of letters, one letter is in no pair. A loop that runs while `left < right` stops just before the last step above. It never looks at the `Z`, and returns `true`.

Looping while `left <= right` fixes this. When the two meet, the middle letter equals itself, so the test that matters is whether it is a mirror letter.

### Cost

Each step settles two letters, so there are about `n / 2` steps. Each looks through a fixed list of eleven letters, which is constant work. That is O(n) time. We keep two positions and that short list, which never grows, so it is O(1) space.
