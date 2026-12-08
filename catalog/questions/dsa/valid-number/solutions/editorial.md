## One pass with flags for what has been read

Read the string once, from left to right, and keep three flags: a digit has been read in the current part, the dot has been read, and the exponent letter has been read. The current part is the number before the exponent letter, or the exponent after it.

Each character is judged by the flags and by itself:

- A digit sets the digit flag.
- A sign is allowed only as the first character, or straight after the exponent letter. Anywhere else it is refused.
- The exponent letter is allowed only if a digit came before it, and only once. It then clears the digit flag, because the exponent needs digits of its own.
- A dot is allowed only once, and never after the exponent letter.
- Any other character is refused.

At the end the string is a number only if the digit flag is set. That rules out a string that stops straight after the exponent letter or a lone sign, and a string with no digits at all.

Time is O(n) and space is O(1), with n at most 20.

On the example `s = "-12.5"`: the sign is first and allowed, the digits set the digit flag, the dot is read once, and the last digits keep the flag set. The answer is true. On `s = "5e"`: the exponent letter follows a digit and is allowed, but it clears the digit flag, and nothing follows it. The answer is false.
