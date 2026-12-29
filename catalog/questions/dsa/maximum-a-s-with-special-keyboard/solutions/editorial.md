## Try every place for the last copy

A copy gives nothing by itself. It costs two presses, and only the pastes after it pay them back. Copy early and each paste is small. Copy late and there is no time to paste.

First, a fact that removes most of the choices. An A typed late can always be typed at the start instead. The screen is then never shorter at any moment, so every copy is at least as big. So we either type an A with every press, or we finish on one copy and paste until the presses run out.

Say that last copy starts after `start` of our `presses`. Select and copy use two more. The rest are pastes, and the text already on the screen counts once too. That makes `presses - start - 1` copies of whatever the screen held.

What should the screen hold at that moment? As much as possible, because every copy multiplies it. So we ask the same question again for `start` presses.

The picture below tries every place for the last copy with 7 presses. Blue is what the first presses made, and orange is what the pastes add. Watch the rows of A's get longer while there are fewer of them.

<figure data-figure="last-copy"></figure>

Nothing is missed, because every place is tried. The trouble is how often each question comes back. The next picture shows the same run as a tree. The two boxes tinted alike at the end both ask about 1 press.

<figure data-figure="repeats"></figure>

Seven presses ask only 6 questions, one of them twice. Fifty presses need 83,316,385. Each extra press multiplies the work by about 1.47, so the time is O(1.47^n). The calls go at most about `n / 3` deep, which is O(n) space.

## Best count for each press total

There are only `n` different questions, one for each number of presses. How we reached a number of presses doesn't matter. Only the count on the screen does. So answer each question once and keep the answer in a box.

A box needs only boxes for fewer presses. So fill them from left to right, and each box is final before anything reads it. This is dynamic programming.

Each box starts at one more than the box before it: one more typed A. Then it tries every place for the last copy, and keeps the largest count.

The picture below fills the boxes for 7 presses. The arrow leaves the box for the presses before the copy, and says how many copies are made. Watch box 7 climb from 7 to 9.

<figure data-figure="boxes"></figure>

### Why nothing is missed

The last press that matters either typed an A or ended a run of pastes. The first case is the box before plus one. The second is one of the places we tried. A copy started too late for a paste adds nothing, so skipping it is safe.

The number of copies is where most solutions slip. With 8 presses and a copy after 4, two presses are left to paste. The screen ends with three copies of 4, which is 12. Counting only the pastes gives 9 as the best answer for 8 presses.

Copies can also build on copies. With 12 presses the best is 36: type 4, make that 12, then make that 36 with two pastes each time. One long run after typing reaches only 30. The boxes find this alone, because each one starts from the best earlier box.

### Cost

Each box looks at every smaller number of presses, so the time is O(n²). For 50 presses that is 1,128 sums. The boxes take O(n) space.
