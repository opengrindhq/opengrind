## Length before each string

The receiver gets one long string. It has to find where each string ends, and a string may hold any character at all.

The first idea is a separator. Join the strings with commas, then split on commas to decode. The picture below runs that on the second example. Watch the decode call: three strings went in, and four come back.

<figure data-figure="split-trap"></figure>

The comma inside `a,b` looks exactly like the commas the join added. Every separator fails this way, because any character can appear in a string. You could mark the separators inside strings with an escape character, but then the escape character needs marking too.

### Say the length first

The decoder needs no separator if it knows how long the next string is. So write each string's length in front of it, then a colon, then the string as it is. We call the length and its colon a header. The colon is there because a length can have more than one digit: it says where the digits stop.

Decoding walks the text from left to right with a position `i`, always at the start of a header. It finds the first colon from `i`, and the digits before it are the length `n`. It takes the next `n` characters whole, then moves `i` past them, to the next header.

The picture below runs both calls on the fourth example, `["2:", "1:a", ":"]`. These strings are hard on purpose: they look like headers. The first three steps pack them into `2:2:3:1:a1::`. The last three unpack it. Watch the tinted characters as decode works: it reads a header, then jumps over the whole string without looking inside it.

<figure data-figure="round-trip"></figure>

So the `2:` inside the first string is never read as a length, and the lone `:` is never read as the colon that ends one. Writing each piece's size before it is called length-prefix encoding. Network messages and file formats use the same trick.

### Why nothing is lost

`i` starts at the first header. Each step moves it just past the string it took, which is exactly where the next header starts. A header's digits hold no colon, so the first colon from `i` is always the header's own. A colon inside a string is never reached, because the decoder jumps over the whole string first.

An empty string still gets its header, `0:`. Decode reads a length of 0, takes nothing, and adds an empty string, so it can't go missing.

Three near misses fail on their own tests. Reading the length as one character breaks once a string has ten characters or more: `edge-two-digit-lengths`. Searching for the colon from the start of the text, not from `i`, finds the first header's colon every time: `edge-digits-and-colons`. A separator join that drops empty pieces loses real empty strings: `edge-all-empty` sends three and gets none back.

### Cost

Encode writes each character once, plus a header of at most four characters for each string. Decode reads each header and copies each string once. So both take O(total characters) time, and the packed text takes O(total characters) space.
