## Cut and join

A rotation is a cut. A left rotation by D cuts the string after its first D letters and puts the front piece behind the back piece. A full turn changes nothing, so only D modulo the length matters. Call that reduced amount k.

The left rotation is `text[k:] + text[:k]`. The right rotation moves the last k letters to the front. That is the same as a left rotation by `n - k`, so it is `text[n - k:] + text[:n - k]`. When k is 0, both give the original string.

Walkthrough on the first example, `text` = interview with D = 3. The length is 9 and k = 3.

| Step | Cut point | Front piece | Back piece | Result |
|---|---|---|---|---|
| Left | 3 | int | erview | erviewint |
| Right | 6 | interv | iew | iewinterv |

The right cut is at 9 - 3 = 6, so the last three letters, iew, move to the front.

Naive code that rotates one letter at a time, D times, is O(n * D) and too slow when both are 100,000. The cut-and-join method builds each result with one copy of the string: O(n) time. The two output strings take O(n) space, and nothing else grows with the input.

When D is a multiple of the length, both cuts land at 0 or the end, and both results equal the input.
