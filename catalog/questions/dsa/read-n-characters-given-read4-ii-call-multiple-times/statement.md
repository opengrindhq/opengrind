You are given a file that you can read only through a helper called `read4`. Each call to `read4` copies up to four characters of the file into a buffer you pass in, and returns how many characters it copied. It returns 0 once the file has no characters left. Each call moves forward through the file. It never goes back.

Write a class whose `read` method reads up to `n` characters from the file into `buf` and returns how many characters it actually read. The method may be called several times on the same object, and each call continues where the last one stopped. A character that was taken from `read4` but not handed out must be given to a later call, in its original order.

`read` returns fewer than `n` characters only when the file has run out. After that, every later call returns 0.

Each object reads the file from its start, so a test that makes several objects reads the file once for each of them.

## Constraints

- The file has at most 100,000 characters.
- Each character is a lowercase letter, a digit or a hyphen.
- `n` is between 0 and 1,000 for each call to `read`.
- A test makes at most 1,000 calls to `read`.
- One object makes at most 100,000 calls to `read4`.
