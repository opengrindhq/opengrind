## Scan once and collect

Each line holds only two facts we need: who asked, and how it went. The first is easy, because the IP address starts the line. The status sits in the middle, behind a request that can be any length.

### Finding the status

It is tempting to cut the line at every space and count. In most lines the status is the ninth word. The picture below reads every line that way. It is a wrong version, so watch where it slips.

<figure data-figure="count-words"></figure>

The path `/my file.txt` has a space in it, so its request is four words, not three. The status moves to tenth place, and this version reads `HTTP/1.1"` instead.

Searching the line for a 5 is no better. The third line has one in its path, `/help/500`, and one in the response size, `512`. Its status is 404.

The quotes are the landmark to trust. A request never contains a double quote, so every line has exactly two. Cut there and we get three pieces: before, request and after. The IP address is the first word of the first piece. The status is the first word of the last one.

### Collecting each address once

Every status has three digits, so a server error is any status that starts with 5. When we see one, we keep the address.

The same address can fail many times, and it must appear once. We could keep a list and search it before each addition. With 100,000 lines that all fail from different addresses, that is about 5 billion comparisons.

A hash set, a collection that holds each value once, does that check in constant time on average. Adding a value it already holds changes nothing.

The picture below runs this on the fourth example. Watch the set. It grows only when a line has a server error and its address is new.

<figure data-figure="collect"></figure>

### Why it is correct

An address enters the set only on a line with a server error, so nothing wrong gets in. Every line is read, so no address with a server error is missed. Nothing is ever removed, so a good response later can't undo an earlier failure.

Checking for 500 alone is a near miss. On the single line of `bad-gateway-trap` the status is 502, and that version returns an empty list.

### Cost

Let `n` be the number of lines. Each is at most 200 characters and is read a fixed number of times, so the time is O(n). The set holds `k` addresses, the ones with a server error, so the space is O(k).
