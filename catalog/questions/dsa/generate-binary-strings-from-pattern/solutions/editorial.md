## Try each question mark in order

Every question mark picks its digit on its own, so the choices mix in many ways. It is easy to miss a string, make one twice, or list them in the wrong order.

The plain way is to write every string of 0s and 1s with the pattern's length. Keep the ones that agree with each fixed digit. With 30 characters there are over a billion strings to write, and at most 16,384 of them can be kept. Nearly all the work goes on strings that break a fixed digit.

So never write those. A fixed digit offers one choice, itself. A question mark offers two. Walk the pattern from left to right and make a choice only at a question mark.

The code holds one list, `chars`, that starts as a copy of the pattern. A helper, `go(i)`, looks at place `i`:

- At a fixed digit, it moves on to the next place.
- At a question mark, it writes `0` and finishes every answer that follows. Then it writes `1` and does the same. Then it writes the `?` back.
- Past the end, the list is a full string, so it saves a copy.

This is backtracking: try a choice, finish everything under it, undo it, and try the next. The picture below runs it on `1?0?`. Watch the way split in two at a `?`, and only there.

<figure data-figure="both-digits"></figure>

### Why it is complete and sorted

Take any string you must return. It names one digit for each question mark, so exactly one way down the tree spells it. The walk goes down every way once, so nothing is missed or repeated.

Now take two answers and find the first place they differ. It is a question mark, where one has 0 and the other has 1. The walk finishes everything under 0 before it tries 1, so the smaller string always comes out first. No sort is needed.

A pattern with no question mark, such as `1010`, has a single way down. The answer is a list holding the pattern itself.

### Leaving a digit behind

All the tries share one list. If a digit stays in it, a later try takes it for a fixed digit. The picture below leaves out the step that writes the `?` back.

<figure data-figure="left-over"></figure>

The test `reuse-trap` catches this. A pattern with a single question mark doesn't, because nothing is tried after it.

### Counting instead

You can also count from 0 to 2^k - 1, where `k` is the number of question marks. Each bit of the count fills one question mark. Each string is made once, but the order depends on which bit goes where. The picture below gives the lowest bit to the first question mark.

<figure data-figure="lowest-bit-first"></figure>

The test `two-question-marks` catches this. Give the highest bit to the first question mark and the order is right, with no recursion.

### Cost

With `k` question marks and `n` characters there are 2^k answers, and saving each one copies `n` characters. The walk itself makes at most `n + 1` calls for each answer, so the time is O(2^k × n). No method can beat that, because the answers alone hold that many characters.

Besides the answers, the space is O(n): the shared list, and one open call for each place.
