## Expand everything

The encrypted string is short, but the string it stands for can be 10^15 characters long. We want one character of it.

The simplest way is to write every piece in full, join them, and take position `k`. The picture below does this for `mn1o2p1`.

<figure data-figure="expand"></figure>

It is correct, but it writes everything to read one character. For a decrypted string of `M` characters, that is O(M) time and O(M) space. No machine finishes that when `M` is 10^15.

## Walk the pieces

A piece's length needs no writing. It is the number of letters times the count. **So we know where each piece ends, and a piece that ends before position `k` can be skipped whole.** This is run-length decoding by position: we use the counts, but never write the copies.

That leaves the piece that holds `k`. It is one group of letters copied again and again. The picture below takes the piece `xyz2`, and asks what every position under the same letter shares.

<figure data-figure="copies"></figure>

**What is left over after full copies names the letter.** In code that is the remainder, `inside % len(letters)`, where `inside` counts the piece's characters before position `k`.

The picture below puts both steps together on `ab1xyz2`, with `k` equal to 6. Watch the numbered boxes: one piece is crossed out, and no letter is ever written in them.

<figure data-figure="walk"></figure>

### Why it is correct

The pieces fill the positions in order, with no gaps. We skip a piece only when it ends before `k`, so the piece that holds `k` is never skipped. The first piece that doesn't end before `k` must hold it. Inside it every copy is the same, so taking out full copies never changes the letter.

A position can also be the last one of a piece. It belongs to that piece, so the test is `k <= last`. On `mn1o2p1` with `k` equal to 4, the piece `o2` ends exactly at 4, and the answer is `o`.

### The near misses

The copies start where the piece starts. The next picture counts from the front of the whole string instead, on the same input.

<figure data-figure="forgot-start"></figure>

A count can also have several digits. The next picture reads only one, on `xy12z2` with `k` equal to 25.

<figure data-figure="single-digit"></figure>

So read digits until the next letter or the end. Positions reach 10^15, too large for a 32-bit integer. Use a 64-bit one in C++ and Java. A JavaScript number holds them exactly.

### Cost

Each character of the encrypted string is read a fixed number of times. For `n` characters that is O(n) time, however large the counts are.

Beyond a few numbers, the code copies only the letters of the current piece, to keep it easy to read. One piece can be nearly the whole string, so that is O(n) space at worst. Remembering where those letters begin in `s` does the same job in O(1) space.
