## Move each letter once

Each letter moves one place, but not all in the same direction. The alphabet is also circular, so `a` and `z` look as if they need special care.

**The plain way.** Start with an empty string. For each letter of `s`, decide which way it moves and add the new letter to the end. The rule is right, but adding to a string can be slow. In some languages it copies everything written so far. With 100,000 letters, that can be about 5 billion letters copied, which is O(n²).

**What to keep.** The letter to write depends only on the letter read. Its neighbours don't matter, and nothing written earlier is needed again. So put each new letter in a list and join the list once at the end. That removes the repeated copying. The walk itself can't be shorter, because every letter has to be read.

The picture below walks `quiz`. Watch the arrow and the green letter: they are always side by side.

<figure data-figure="walk"></figure>

**What about the ends?** To *wrap* is to leave one end of the alphabet and come round at the other. Only `a` moving back or `z` moving forward would wrap. The next picture gives each letter its place, from 0 to 25, and shows which way those two really move.

<figure data-figure="ends"></figure>

So no letter ever wraps, and plain plus one or minus one would do. The code still takes the remainder after dividing by 26 (modulo 26), which is how a circular alphabet is usually written. It would matter if letters moved further, or if the vowels changed.

In C++, Java and JavaScript, the code moves back by adding 25 and taking the remainder. That lands on the same letter as minus one, and the number never goes below zero. There the remainder is needed, to bring the sum back under 26.

**Why it is correct.** Every letter is either one of the five vowels or not, so exactly one of the two rules fits it. The code asks that question once per letter and makes that one move. The letters are written in the order they are read, so each stays at its own index.

**Asking about the ends first.** The circular alphabet tempts people to handle `a` and `z` before anything else. The test `az-pair` catches this: `az` must become `by`.

<figure data-figure="wrap-too-soon"></figure>

**A short vowel list.** The other common slip is to leave out `u`. Nothing crashes, and any string without a `u` still comes out right. The second example, `quiz`, shows it, and so does the test `single-u`.

<figure data-figure="missing-u"></figure>

**The cost.** For a string of n letters, there is one pass, with the same small amount of work for each letter. Checking a letter against five vowels never takes more than five comparisons. That is O(n) time. The new string has n letters, so the space is O(n).
