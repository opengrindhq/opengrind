You can read a file only through a helper, `read4`. Each call to `read4` copies the next characters of the file, up to four, into a buffer (an array of characters) you pass in. It returns how many it copied. That is four until fewer than four are left, and 0 once the file has run out. `read4` never goes back.

Write a class with a method `read(buf, n)`. It copies the next `n` characters of the file into `buf`, from the start of `buf`, and returns how many it copied. `buf` has room for `n` characters.

`read` may be called many times on the same object. Each call continues where the last one stopped, so no character is skipped or repeated.

`read` returns fewer than `n` only when the file runs out. After that, every call returns 0.

The picture shows the file and the calls of the first example. An example's output shows the characters each call put in `buf`.

<figure data-figure="question"></figure>

## Constraints

- The file has at most 100,000 characters, and may be empty.
- Each character is a lowercase letter, a digit or a hyphen.
- `n` is between 0 and 1,000.
- A test makes at most 1,000 calls to `read`.
- One object may call `read4` at most 100,000 times.
