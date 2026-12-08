You manage uploads for a course of `n` videos, numbered 1 to `n`. Each video is uploaded at most once, and the uploads can come in any order.

At any moment, the run is the count of videos that are uploaded in a row starting from video 1: the largest `i` for which videos 1 through `i` are all up. It is 0 while video 1 is still missing.

Build a class `UploadPrefix` with these methods:

- `UploadPrefix(n)` starts a course with `n` videos, none uploaded yet.
- `upload(video)` marks `video` as uploaded.
- `longest()` returns the current run.

## Constraints

- `1 <= n <= 10^5`
- `1 <= video <= n`, and no video is uploaded twice.
- At most `2 * 10^5` calls to `upload` and `longest` are made in total.
- At least one call to `longest` is made.
