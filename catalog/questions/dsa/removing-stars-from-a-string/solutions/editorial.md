## Cut out the first star each round

A star's letter is not always the character right beside it. In `abc*d**e`, the last star has another star on its left. The letter it takes, `b`, stands five places back.

The first star is the easy one. Only letters stand before it, and none is cancelled yet. So it takes the letter right beside it.

Cut those two characters out and join the ends. What is left is a shorter string with one star fewer, and the same rule works again. Repeat until no star is left.

The picture below runs this on `abc*d**e`. Watch the tinted cells: they are what each round reads to find its star.

<figure data-figure="first-star-out"></figure>

It is correct, because the stars are handled from left to right, each with its nearest standing letter. But every round starts at the front again and reads letters it has already read. Take 60,000 letters followed by 40,000 stars. The rounds then read about 1.6 billion letters. That is O(n²) time, with O(n) space for the copy.

## Keep the standing letters on a stack

We don't need to search. The letters still standing are in order, so the nearest one to a star is always the newest one.

So read the string once and keep the standing letters in a list:

1. A letter goes on the end.
2. A star removes the letter at the end.

We add and remove only at one end, so the list is a stack. Its top is the newest standing letter.

The picture below reads the same string. Watch the last star. Its arrow passes over everything already crossed out, and `b` is on top of the stack, waiting.

<figure data-figure="standing-letters"></figure>

At the end, the stack from the bottom up is the answer.

### Why it is correct

After each character, the stack holds exactly the letters still standing, in their original order. A new letter is the furthest right, so it belongs on top. A star's nearest standing letter is then the top one. When it goes, the letter below is nearest for the next star.

The question promises that every star has a letter to cancel. So the stack is never empty when a star arrives. It can be empty afterwards: `xy**z*` leaves nothing, and the answer is an empty string.

### The trap: forgetting what is gone

It is tempting to walk left from each star in the string as it was given, and mark the first letter found. Two stars can then find the same letter. The picture below shows it: the last star stops at `d` again, so `b` is never cancelled. This version returns `abe`, but the answer is `ae`.

<figure data-figure="same-letter-twice"></figure>

### Cost

Each letter goes on the stack once and comes off at most once, and each star does one removal. So this is O(n) time. With no stars, the stack holds every letter: O(n) space.
