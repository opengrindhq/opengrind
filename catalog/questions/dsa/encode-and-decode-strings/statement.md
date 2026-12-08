Design a class `Codec` with two methods.

`encode` takes a list of strings and returns one string that holds all of them.

`decode` takes that string and returns the original list, with every string exactly as it was. Empty strings and strings with spaces, line breaks or any other character must come back unchanged.

Two machines share only the encoded string. The sender calls `encode` and the receiver calls `decode` on what arrives. You may not use eval or any built-in serializer.

## Constraints

- `1 <= strs.length <= 200`
- `0 <= strs[i].length <= 200`
- Each character has a code from 0 to 255. Any of them can appear in a string.
