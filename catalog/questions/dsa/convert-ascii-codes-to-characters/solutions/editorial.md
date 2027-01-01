## Make a longer text each time

The computer already knows which character each code stands for. The choice left to us is how to build the string.

First, the conversion. Every language has a short way to do it: `chr(code)` in Python, `(char) code` in Java and C++, and `String.fromCharCode(code)` in JavaScript. So 72 gives `H` and 105 gives `i`.

Now the building. The first idea is to start with an empty text and write `text = text + ch` for each code. That line makes a new text. It copies everything written so far, then adds one character.

The picture below runs this on the last example, which has six codes. Watch the grid: each row is one pass, and its grey boxes are characters copied again.

<figure data-figure="longer-text"></figure>

The answer is correct, because the characters are added in order. The copying is the problem. For six codes we write 1 + 2 + 3 + 4 + 5 + 6 = 21 characters to get a text of 6.

For 100,000 codes, that is about 5 billion characters. The time is O(n²), and the space is O(n) for the text. Some languages spot this pattern and skip the copy, but it is better not to depend on that.

## Convert each code and join

Each code gives one character, and nothing later changes it. So there is no need for a complete text after every pass. We can put each character aside as a piece and build the string once, at the end.

The picture below uses the same codes. Watch the lower row: each piece stands straight below its code, and the earlier pieces never move.

<figure data-figure="one-pass"></figure>

Python and JavaScript keep the pieces in a list and join them. Java uses a `StringBuilder`, a text that can grow at its end. A C++ `string` can grow in the same way with `+=`.

### Why it is correct

Every code is read once and adds exactly one piece at the end. So no character is lost, and piece `i` always comes from code `i`.

### Mistakes to avoid

**Adding the number instead of its character.** In Java, `pieces.append(code)` with an integer adds its digits. On `[72, 105]` it returns `72105`, not `Hi`. Convert first.

**Cleaning up the spaces.** Code 32 is a space, and it belongs in the answer. Stripping the result turns `[32]` into an empty string, but the answer is one space.

**Adding an offset.** Some tasks number the letters from 0, and there you add the code of `A`. Here each number is already the full code, so use it as it is.

### Cost

Call the number of codes n. Each code takes one conversion and one addition at the end, and the join writes each character once. That is O(n) time. The pieces and the answer hold n characters each at most, so the space is O(n).
