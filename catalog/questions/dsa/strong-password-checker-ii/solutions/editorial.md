## Check the rules one after another

Each rule is easy alone. The mistakes hide at the edges: the last two characters, a length of exactly 8, a symbol that isn't on the list.

A strong password must meet every rule, so one broken rule is enough to answer false. We can check them in any order, and the length is the cheapest.

Next come the four kinds: lowercase, uppercase, digit and special. Each needs to appear only once, anywhere. So keep one true or false for each kind. They all start false. Such a value is called a flag.

The picture below walks the second example. Watch the uppercase box.

<figure data-figure="kinds"></figure>

A missing kind shows only at the end, because any later character could still have supplied it.

### The repeat rule, and the last pair

The last rule needs a second walk. It compares every character after the first with the one before it.

A password of 10 characters has 9 such pairs, and all 9 must be compared. The picture below shows a wrong loop that ends one pair early, on the test `double-at-end`.

<figure data-figure="last-pair"></figure>

The correct loop goes on to the last character and finds the matching pair.

### Cost

The code walks the password at most twice, so the time is O(n) for `n` characters. It keeps four flags and a fixed list of twelve symbols, so the space is O(1).

## Check every rule in one pass

The two walks read the same characters. Can one walk do both jobs?

It can, because neither job needs much memory. A kind that has appeared can't be undone, so its flag remembers all we need. The repeat rule only looks one character back.

So at each character, ask two things. Is it the same as the one before? If not, which kind is it? The picture below runs this on the first example. The tinted pair is what each step compares, and the boxes are the flags.

<figure data-figure="one-pass"></figure>

The first character has nothing before it, so the code skips that comparison.

The two jobs end differently. A matching pair settles the answer at once, because no later character can separate the two. The picture below shows that on the fourth example.

<figure data-figure="stops-early"></figure>

Four true flags settle nothing early. A pair further on may still match, so the walk must reach the end before it can say true. Returning true too soon also fails `double-at-end`: all four kinds have appeared before its last character is compared.

### Why it's correct

The code says true only after three things hold. The length is at least 8, every pair of neighbours was compared and differed, and every kind appeared. Those are exactly the rules. It says false only when one of them is broken.

A symbol outside the list needs care. It sets no flag, but it is still compared with its neighbours. Counting any symbol as special fails the test `special-outside-set`, where the only symbol is `~`.

### Cost

One walk with constant work at each character is O(n) time. The four flags take O(1) space. That is the same growth as before, with one walk in place of two. It also suits a password that arrives one character at a time.
