## Keep what read4 gave you, and hand it out in order

`read4` gives four characters at a time, but a call may ask for two. The other two have already left the file, and `read4` never goes back. Where do they go?

The simplest version calls `read4`, copies what this call needs, and forgets the rest. That works when `read` is called only once. The picture below runs it on `example-4`, where the calls ask for 2, 3, 4 and 1 characters. Watch the end of the first chunk, the piece `read4` gives.

<figure data-figure="drop-rest"></figure>

The first call copies `ab` and drops `cd`. The second should return `cde`, but it gets only `ef`.

So those characters must outlive the call. A variable inside `read` is gone when it returns, but a field of the object stays. The object keeps two fields:

- `chunk`, the characters from the last `read4`;
- `at`, the place in `chunk` of the next unused character.

Each call takes characters from the chunk first. It calls `read4` only when the chunk is used up. A chunk of characters held between a source and its reader is called a buffer.

The picture below runs this on the same calls. Each step hands over one character, until the file ends. Watch `c` and `d`: they wait in the chunk after the first call, and the second call starts with them.

<figure data-figure="keep-rest"></figure>

Calls and chunks no longer have to line up. The first chunk serves two calls, and the second call takes from two chunks.

### Why nothing is lost or repeated

A new chunk replaces the old one only when every character of the old one was handed over. So nothing is lost. `at` moves on by one with each character, so nothing is given twice. The chunks come in the file's order, and so do the characters inside each one.

The loop stops for two reasons only: the call has its `n` characters, or `read4` returned 0. So a short answer always means the file has ended.

### The traps

- **Stopping after one chunk.** `larger-than-file` asks for 20 characters from a file of 7. One `read4` gives only 4, so the call must keep going.
- **Trusting the chunk to be full.** The last one may hold fewer than four characters. Use the count that `read4` returned.
- **Forgetting to move `at` back to 0** when a new chunk arrives. Otherwise the object starts in the wrong place of the new chunk, or past its end.

### Cost

Each character handed over takes constant work, so a call that asks for `n` takes O(n) time. The object calls `read4` about once for every four characters. After the file ends, each further call that asks for characters makes one more `read4`, which returns 0. The chunk holds at most four characters, so the extra space is O(1).
