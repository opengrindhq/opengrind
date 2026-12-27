A course has `n` videos, numbered 1 to `n`. They are uploaded one at a time, in any order. Each video is uploaded at most once, and some may never be uploaded.

At any moment, the run is the largest `i` for which videos 1 through `i` are all uploaded. It is 0 while video 1 is missing.

Build a class `UploadPrefix` with these methods:

- `UploadPrefix(n)` starts a course of `n` videos, none uploaded yet.
- `upload(video)` marks `video` as uploaded. It returns nothing.
- `longest()` returns the current run.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= video <= n`, and no video is uploaded twice.
- At most `2 * 10^5` calls to `upload` and `longest` are made in total.
- At least one call to `longest` is made.
