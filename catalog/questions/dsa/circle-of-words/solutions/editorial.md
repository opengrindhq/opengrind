## Try every order

One word may fit after several others, and the list doesn't say which to pick. A choice that looks fine now can leave words that fit nowhere later.

So start by trying them all. A circle can be read from any of its words, so begin with the first one. Add any unused word that starts with the last letter so far. At a dead end, take the last word out and try another. This is called backtracking.

The picture below runs it on the fourth example. Watch the first choice after `arc`: `coma` fits, but nothing can follow it.

<figure data-figure="every-order"></figure>

It is correct, because every order that fits is tried. It is also slow. When many words fit at each step, the number of orders grows like n!, so it takes O(n!) time. It uses O(n) space for the line of words. Even a few dozen words can be too many.

## Balanced counts and one group

We only need to know whether a circle exists, not what it is. So we look for what every circle must have, and check that.

### Each letter needs as many starts as ends

Only a word's first and last letters matter. Draw each letter as a dot, and each word as an arrow from its first letter to its last.

In a circle, each word that arrives at a letter is followed by one that leaves it. So every letter must start as many words as it ends. The picture below counts both, one word at a time.

<figure data-figure="count-ends"></figure>

When one letter's counts differ, no circle exists. The second example shows it.

<figure data-figure="unequal"></figure>

### The words must be in one group

Equal counts are not enough. Take `ab`, `ba`, `cd` and `dc`. Every letter has one start and one end. But no word leads from `a` or `b` to `c` or `d`.

So we also check that the words tie all their letters into one group. Each word joins the groups of its first and last letter. A structure that joins groups this way is called union-find. Each letter points towards the root that names its group. The picture below joins the letters of the fourth example.

<figure data-figure="join"></figure>

Now the four words that fail. Watch the counts come out equal while the arrows end at two different roots.

<figure data-figure="two-groups"></figure>

### Why the two checks are enough

Follow unused words from any letter. With equal counts, we can only get stuck back at the letter where we began. That gives one loop.

Words may be left over. Since there is one group, one of them touches the loop, and a second loop starts there. Put it inside the first. The picture below does this with the four words that gave the dead end.

<figure data-figure="stitch"></figure>

Repeat until no words are left, and one circle uses them all. A route like this, using every arrow once and ending where it began, is called an Eulerian circuit.

### Details that matter

- Check only the letters that some word starts or ends with. Each other letter is a group of its own, so counting it turns a true answer false.
- A word such as `aa` adds a start and an end to the same letter, so it never upsets the counts. It still has to be in the same group as the rest.

### Cost

Each word takes one step to count and one join. There are only 26 letters, so a join takes constant time. That is O(n) time for n words. The counts and groups hold 26 entries each, so the space is O(1).
