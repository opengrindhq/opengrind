## Keep what read4 gave you, and hand it out in order

read4 always gives up to four characters, but a caller may ask for one. Whatever is left over from the last chunk has to wait for the next call. The object keeps the chunk and a position in it between calls.

Each read copies characters from the chunk into the buffer. When the chunk runs out, read4 is called for the next one, and the position goes back to the start of it. The loop stops when n characters are copied, or when read4 returns 0 because the file has ended.

After the end of the file, read4 keeps returning 0. The object then stops with the characters it has, and later calls return 0 without losing track.

Time is O(n) for a call that copies n characters, and each character is copied once. Space is constant: one chunk of four and a position.

Walk through example-3, the text `abcdefghijkl`. The first call asks for one character. read4 gives `abcd`, the call copies `a`, and `bcd` waits in the chunk. The second call asks for two and gets `bc`, leaving `d`. The third call asks for seven. It takes `d` from the chunk, then reads `efgh`, then `ij`, and returns `defghij`, leaving `kl`. The last call asks for five, takes `kl`, finds the file has ended, and returns `kl`.

Each read4 call moves the file on by four characters, so the number of read4 calls is about a quarter of the characters read, plus one for the end of the file.
