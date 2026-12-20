Design a class `Codec` with two methods.

- `encode` takes a list of strings and returns one string that holds all of them.
- `decode` takes that one string and returns the original list.

Every string must come back exactly as it went in, in the same order. That includes empty strings, and strings with spaces, line breaks, commas, colons, digits or any other character.

<figure data-figure="question"></figure>

The two calls may run on different machines that share only the encoded string. Don't use eval or a built-in serializer.

## Constraints

- `1 <= strs.length <= 200`
- `0 <= strs[i].length <= 200`
- Each character has a code from 0 to 255, and any of them can appear in a string.
