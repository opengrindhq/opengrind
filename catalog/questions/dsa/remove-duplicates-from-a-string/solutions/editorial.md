## Compare each letter with the ones before it

A letter alone doesn't tell us whether to keep it. That depends on what came before it, and its first copy may be far back.

The simplest way is to go and look. Take the letters from left to right. For each one, read `s` from the front. If we meet an equal letter first, this one is a repeat, so remove it. If we reach the letter itself, nothing before it was equal, so keep it.

The picture below does this on `programming`. Watch the blue letters: they are read again and again.

<figure data-figure="look-back"></figure>

It is correct, because it checks exactly what the question asks. The trap is to stop one place too late. A letter compared with itself is always equal, so every letter would be removed. Any test shows it, even `single-letter`.

The cost depends on the string. With only 26 different letters, the first copies are often near the front, and each reading is short. But take 200,000 `a`s followed by 200,000 `z`s, the test `two-blocks`. Every `z` reads past all the `a`s, which is about 40 billion comparisons. So the worst case is O(n²) time. The space is O(1) beyond the answer.

## One pass with a record of the letters kept

Each reading above asks one thing: has this letter come before? It doesn't matter where. So we can remember the letters we kept, and never read `s` again.

Read `s` once, with a record of the letters kept. For each letter:

1. If it is in the record, it is a repeat. Remove it.
2. If not, add it to the answer, `out`, and to the record.

The picture below runs this on `programming` again. It draws the record as 26 boxes, one for each letter of the alphabet. Watch the lower arrow: each letter looks at one box only.

<figure data-figure="one-look"></figure>

In the code the record is `seen`. Python stores it as a set, which can tell quickly whether it holds a letter. The other languages use 26 true-or-false values, like the boxes.

### Why it is correct

The first copy of a letter is not in the record, because only an equal letter could have put it there. So it is kept, and it joins the record. Every later copy finds it there and is removed. Letters join `out` as they are read, so they keep their order.

When every letter is different, nothing is removed. When all are equal, as in `zzzzz`, only the first stays.

### The trap: keeping the last copy

Remembering the latest index of each letter also leaves one copy of each, but the wrong one. On `abcba`, the test `mirror`, it returns `cba`.

<figure data-figure="last-copy"></figure>

### The trap: checking only the last letter kept

This removes a repeat only when it stands right after its first copy. On `abcabc`, the test `repeated-block`, it removes nothing.

<figure data-figure="letter-before"></figure>

### Cost

Each letter is read once, with one look in the record. That is O(n) time: 400,000 looks for `two-blocks`, instead of 40 billion comparisons. The record never holds more than 26 letters, so the space is O(1) beyond the answer.
