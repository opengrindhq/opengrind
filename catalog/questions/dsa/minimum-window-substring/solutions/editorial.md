## Try every start

For each start position, extend the end one letter at a time until the piece holds every needed letter. The first complete end gives the shortest piece for that start, so stop there. Keep the shortest piece over all starts, and only replace it on a strictly shorter piece, so ties go to the left.

This is simple and correct. It is also slow. Each start may scan most of the rest of s, and with 100,000 letters that is about 5 billion steps in the worst case: O(n^2) time, plus O(|t|) to set up the counts for each start. It is fine on short strings, but it is too slow at the largest limits.

## Slide a window with counts

Keep a count of each letter of t, and a count of how many letters are still missing. Move the right end across s. Each new letter lowers its count, and the missing count drops only when a letter that was still needed is taken in.

When nothing is missing, the window is complete. Move the left end forward while the window still holds everything, that is, while the left letter is spare. Then record the window if it is the shortest so far, and drop one needed letter from the left to make it incomplete again.

Take s = pivotal and t = tal. The right end moves letter by letter. Nothing is missing only once the last letter l arrives, so the first complete window is the whole word. The left end then moves past p, i, v and o, which t does not need, and stops at t, which it does. The window is tal, length 3, and that is the answer.

Each end only moves forward across s, so each letter enters and leaves once. The time is O(n + m), and the counts take constant space for ASCII letters.
