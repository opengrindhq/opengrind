## Try one block, then two, and so on

You can insert any letter anywhere, so there are a great many ways to complete a word. We need the one that inserts the fewest.

Look at the finished string instead. It is `abc` written some number of times. Its length tells us how many letters were inserted: its length minus the length of the word. So we want the shortest valid string that holds the letters of the word in order.

The simple way is to try them all, shortest first. Write `abc` once and look for the letters of the word from the left. If they don't all fit, write it twice and look again. The picture below does this for `word = "cbab"`.

<figure data-figure="lengths"></figure>

This always ends. Each letter can have a block of its own, so a word of `n` letters never needs more than `n` blocks.

The slow part is starting again for every length. There can be `n` tries, and each reads up to `3n` letters. That is O(n²) time. The positions found take O(n) space.

## Match each letter as early as possible

Every try finds the same first letters in the same places. A longer text only adds boxes at the end. So one walk is enough, with the row of `abc` going on for as long as we need.

Land each letter of the word on the next box that holds it. The boxes passed over are exactly the letters to insert. In the picture below, watch the orange boxes: each one adds 1 to the count.

<figure data-figure="gaps"></figure>

### Why the next box is safe

Take any way of placing the word, and move a letter back to the first box it could use. It still comes before the letter after it, so the placement still works. So no plan can put the last letter further left than we do, and none ends in fewer blocks. Taking the nearest choice each time, when it can't hurt later, is called a greedy method.

### Count with one subtraction

The long row never has to be written. Give the letters numbers: `a` is 0, `b` is 1, `c` is 2. Keep `expected`, the number of the letter that is due next.

The letters to insert are the ones from the due letter up to the letter read. That is `letter - expected`, or 3 more when the result is below zero. The remainder after dividing by 3 covers both cases. The picture below shows the same word again, on a ring.

<figure data-figure="around"></figure>

After the word ends, the last block may still be open. The same idea closes it: `(3 - expected) % 3` more letters, which is 0 when `a` is due.

In C++, Java and JavaScript, `%` keeps the minus sign, so `-2 % 3` is `-2`. That is why the code there adds 3 and takes the remainder again.

### The trap

It is tempting to say that a letter behind the due one needs nothing before it. The picture below does that on `word = "ba"`. It returns 3, but the answer is 4.

<figure data-figure="no-turn"></figure>

The other slip is to stop when the word stops. On `word = "abca"`, no letter is missing before the last `a`, but `bc` must still follow it. The answer is 2, not 0.

### Cost

Each letter takes one subtraction and one remainder, so this is O(n) time. Only two numbers are kept, so it is O(1) space.
