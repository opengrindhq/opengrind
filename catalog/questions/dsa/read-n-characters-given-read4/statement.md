You can read a file only through a helper, `read4`. Each call to `read4` copies the next characters of the file, up to four, into the front of a buffer you pass in. A buffer is an array of characters, and this one has four places. The call returns how many characters it copied. That is four until fewer than four are left, and 0 once the file has run out. `read4` never goes back.

Write a class with a method `read(buf, n)`. It copies the first `n` characters of the file into `buf`, in order, and returns how many it copied. If the file has fewer than `n` characters, copy them all and return that smaller number. `buf` has room for exactly `n` characters.

`read` is called once in each test, and it starts at the beginning of the file.

The picture shows the file of the first example, with the empty `buf` under it. An example's output shows the characters that `read` put in `buf`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= file length <= 500`
- `1 <= n <= 1000`
- The file has only English letters and digits.
