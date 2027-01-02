## Write the message, then count

The codes have different lengths, and nothing separates them. A marker of a few characters can also stand for a billion letters.

Start with where each code ends. Look two places past its first digit. If a `#` is there, the code is two digits and the `#`. If not, it is one digit. A `[` right after the code starts its marker, and the number runs to the `]`.

Then do what the string says. Write each letter as many times as its marker asks, and count the letters at the end. The picture below does this for the fourth example, `s = "110#[12]1"`. Watch the message grow.

<figure data-figure="build"></figure>

It is correct, but the message is the problem. The string `1[1000000000]` has 13 characters and stands for a billion letters. Time is O(n + L) and space is O(L), where `n` is the length of `s` and L is the length of the message. L can pass a trillion, so neither fits.

## Scan once and add repeats

We never needed the letters themselves, only how many there are. All the copies from one code are the same letter, so together they change one total. One sum does the work of writing and counting them all.

Keep 26 totals, one for each letter. Read a code and its marker, add the number of copies to that letter's total, and jump to the next code. A list of totals like this is called a count array, or a frequency array.

The picture below runs this on the same string. The arrow marks the place two past the start of each code, where a `#` would be. At the last code the string ends before that place, so there is no arrow.

<figure data-figure="add-up"></figure>

The last code adds 1 to a total that already holds 1. The same letter can come back later, so we always add and never overwrite.

### Why it's correct

The string is valid, so a `#` only ever closes a two-digit code. A `#` two places past the first digit must therefore belong to this code. If it is not there, or the string ends first, the code has one digit. So every code is read exactly as it was written, and the jump past its marker lands on the start of the next one.

Each letter of the message comes from exactly one code. That code adds all its copies to the right total, once.

### The traps

- **Joining two digits too early.** In `110#`, the first two digits look like 11. Only the `#` says which digits go together, and it belongs to the 10. The test `ambiguous-ten` catches this.
- **Treating the marker as extra copies.** `5[4]` means four E's in total, not five. The test `bracket-trap` catches a count of one followed by four more.
- **Reading one digit of the marker.** `26#[10]` is ten Z's. The number runs all the way to the `]`. The test `last-letter-repeat` catches this.
- **Totals that are too small a type.** One marker fits in 32 bits, but a few of them added up do not. C++ and Java need a 64-bit type, and the test `max-repeats` shows it.

### Cost

Each character belongs to one code or one marker, and is read a fixed number of times. That is O(n) time. The 26 totals don't grow with the string, and a marker's number has at most 10 digits, so the extra space is O(1).
