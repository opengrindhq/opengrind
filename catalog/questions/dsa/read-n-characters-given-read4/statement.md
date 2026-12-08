You have a file, but you can only get at it through a helper called `read4`. Each call to `read4` takes a buffer with room for four characters, fills in the next characters of the file, and returns how many it wrote: a number from 0 to 4. It keeps its own place in the file, so each call picks up where the last one stopped. Once nothing is left, it returns 0.

Write `read(buf, n)`. It copies up to `n` characters from the file into `buf`, in order, and returns how many characters it copied. If the file has fewer than `n` characters left, copy what is there and return that smaller count. Use `read4` only; you cannot look at the file any other way.

`read` is called once per test, and `buf` has room for `n` characters. Each test starts reading the file from its beginning.

## Constraints

- `1 <= file length <= 500`
- `1 <= n <= 1000`
- The file has only English letters and digits.
