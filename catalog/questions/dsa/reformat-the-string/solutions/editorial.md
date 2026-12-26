## Split into two piles, bigger pile first

Two letters may never be neighbours, and neither may two digits. The hard part is knowing when no arrangement exists, and which kind has to come first.

### Try every order

The plain way is to try every order of the characters and check the neighbours in each. A string of 10 characters already has over 3.6 million orders. At 500 characters this never finishes.

Most of that work is wasted. Trade one letter for another in an arrangement, and it still works. So only two numbers matter: how many letters there are, and how many digits. Put the letters in one pile and the digits in another, and look at the sizes.

### When no arrangement exists

Lay out the smaller pile first. Its characters leave a place between each neighbouring pair, and one more at each end. So there is one more place than there are characters. Each place can hold only one character of the other kind.

The picture below shows this for `abcde1`, where the smaller pile is a single digit.

<figure data-figure="places"></figure>

So if the sizes differ by more than one, return an empty string. The next picture shows what happens without that check.

<figure data-figure="no-check"></figure>

### When the piles are the same size

Every string that passes this check has an arrangement, and we can build it. Start with equal piles. Add one character from the first pile, then one from the second, and repeat. This is called interleaving two lists. Each new character comes from the other pile, so it never matches the kind before it.

<figure data-figure="equal-piles"></figure>

### When one pile is bigger by one

Always starting with a letter looks safe, and it passes all three examples. Watch it on `27x`, which has more digits than letters.

<figure data-figure="letters-lead"></figure>

Two digits have one gap between them, and the only letter must go there. So the digits must be at both ends. In general, the bigger pile has to lead, whichever kind it is.

<figure data-figure="bigger-leads"></figure>

### Why it's correct

An empty string is returned only when the bigger pile has more characters than there are places. In that case no order can work.

Otherwise the sizes differ by at most one. Each character of the first pile is followed by one from the second, until the second runs out. At most one character is then left, and it comes right after the other kind. So every character is used once and no two neighbours match.

A string of one character needs no special case. One pile holds it, the other is empty, and the sizes differ by one.

### Cost

One pass over the string makes the piles in Java, C++ and JavaScript. Python makes two short passes, one for each kind. One more pass builds the answer. So the time is O(n), for `n` characters.

The two piles hold all `n` characters between them, and so does the answer. That is O(n) space.
