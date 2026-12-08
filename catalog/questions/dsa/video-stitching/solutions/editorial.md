## Try every set of clips

Try sets of clips in order of size, starting with one clip. For each set, sort the clips by start and extend a reach from 0 while the next clip starts no later than the reach. If the reach gets to `time`, the set works, and its size is the answer. This is correct, but the number of sets doubles with every clip, so it is only usable for a handful of clips.

## Cover each prefix of the event

Let `best[t]` be the fewest clips that cover the stretch from `0` to `t`. Some clip contains `t`, say `[s, e]` with `s < t <= e`, and the other clips must cover up to `s`. So `best[t]` is one more than the smallest `best[s]` over the clips that contain `t`. That is O(time × n) time and O(time) space.

## Furthest reach sweep

Keep a cover that runs from `0` to `covered`. Walk a point `p` from `0` to `time - 1`, and keep `reach`, the furthest end among clips that start at or before `p`. When `p` reaches `covered`, the cover has run out. Take the clip that reaches `reach`, count it, and move `covered` to `reach`. If `reach` does not pass `p`, no clip can continue the cover, so the answer is `-1`.

Take `clips = [[0,3],[3,5],[2,6],[5,9]]` with `time = 9`. The furthest ends are `3` at point 0, `6` at point 2 and `5` at point 3, and `9` at point 5. At point 0 the cover runs out, so take the clip to 3. At point 3 the cover runs out again, and the best clip that starts by then reaches 6. At point 6 the reach is 9, and that is the third clip. The answer is 3.

Each point and each clip is handled once, so the time is O(n + time), and the furthest-end table takes O(time) space.
