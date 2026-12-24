## Walk the word and the abbreviation together

The two strings don't line up. One character of `abbr` may stand for one letter of `word`, and two characters may stand for ten.

You could rebuild every abbreviation of `word` and look for `abbr` among them. Each letter is either kept or cut, so a word of 20 letters has 2²⁰ of them, about a million. That is wasted work, because `abbr` already says what to do at every point.

So follow it. Keep a position `i` in the word and a position `j` in the abbreviation, and read `abbr` from left to right:

- **A letter** was kept. The word must have the same letter at `i`. Move both positions on by one.
- **A digit** starts a number. Read all the digits that follow it too, then move `i` forward by the whole number.

A number says how many letters were cut, not which ones. So there is nothing to compare: any letters will do.

The picture below walks the last example, `u10n1`. Watch `i` jump ten letters while `j` only steps past two digits. The box marked "end" is the place just past the last letter.

<figure data-figure="walk"></figure>

Two positions moving through two strings, each at its own speed, is called two pointers.

### Read the whole number

Digits next to each other are one number. The picture below makes the common mistake of treating each digit as its own count.

<figure data-figure="digit-trap"></figure>

A zero is refused only as the first digit of a number. That one check covers both `a0b`, which cuts an empty run, and `02`, which has a zero in front.

### Finish both together

Every letter of the word must be accounted for once. That can fail in two ways at the end.

The abbreviation may still have a letter when the word has run out. In the second example, the number takes the last `p` as well:

<figure data-figure="too-many"></figure>

Or the abbreviation may run out first, with letters of the word left over. A last number may also jump past the end. One check after the loop catches both: `i` must equal the length of the word. For `word = "a"` and `abbr = "2"`, `i` ends at 2 but the length is 1, so the answer is `false`.

### Why it's correct

Each piece of `abbr` can be read in only one way, so `i` is always at the only place it can be. A letter that doesn't match can't be fixed by an earlier choice, because there was none. And if every piece fits and `i` ends exactly at the end, the numbers name the runs to cut. They never touch, since a letter stands between any two numbers.

### Cost

Let `m` be the length of `abbr`. The walk reads each of its characters once, and a jump over cut letters is a single addition. That is O(m) time, which is within O(n + m) for a word of length `n`.

The space is O(1): two positions and one number. The Python code also copies the digits of one number to read it, at most ten characters here.

In Java and C++, `i` is a 64-bit integer. A number can be as large as 2,147,483,647, and adding it to `i` could overflow a 32-bit one.
