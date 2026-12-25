## Keep or replace at each position

One number in a form is easy to handle. The hard part is that a form may hold several numbers, and two of them may never touch.

A natural first try is one run per form: pick where it starts, pick where it ends, and write its length. The picture below runs that on `pqr`. Watch the row for `1q1`.

<figure data-figure="one-run"></figure>

It makes seven forms and misses `1q1`, which has two runs. Adding a loop for a second run doesn't fix this for good. A longer word can hold three runs, or four.

So don't choose runs for the whole word. Stand at one position and ask what can happen there. There are two kinds of choice:

- **Keep the letter.** The next choice is at the next position.
- **Replace a run that starts here.** Write its length. The next choice is at the first letter after the run.

One rule limits the second choice. If the last thing written is a number, a new run would touch the one before it. So after a number, the only choice is to keep the letter.

The picture below tries every choice on `xy`. Watch the box that holds `1`: one of its two lines is crossed out.

<figure data-figure="choices"></figure>

In code, a function handles one position. It writes a piece, calls itself for the rest of the word, then takes that piece back off before the next choice. This is called backtracking. A flag tells each call whether the last piece was a number.

### Why each form comes up once

Look at any form from the side of the letters: each one is either kept or replaced. Replaced letters that stand side by side must be one run, because touching runs aren't allowed. So once you know which letters are kept, there is only one form to write.

The picture below shows this on `pqr`, in the order the walk finishes the forms. Every row keeps a different set of letters.

<figure data-figure="every-pattern"></figure>

This also gives the count. Each letter has two choices, so a word of `n` letters has 2^n forms.

### The traps

Leaving out the rule makes `xy` return `11` as a fifth form. That reads as eleven letters. The test `two-letters-st` catches it.

Another slip is to stop the run one letter early, so it never reaches the end of the word. Then even `m` loses its form `1`. The test `one-letter` catches it.

### Cost

The walk makes 2^(n + 1) - 1 calls. Of those, 2^n finish a form, and joining its pieces takes up to `n` steps. So the time is O(n × 2^n). No method can do much better, because that many forms must be written out. With 15 letters there are 32,768.

Besides the answer, only the unfinished form and the open calls are held. Both are at most about `n` long, so the extra space is O(n). The answer itself takes O(n × 2^n).
