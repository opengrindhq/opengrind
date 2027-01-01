## Grow every valid string

The count is easy for two characters, because we can list all four strings. At length 20,000 no list can be written. We need to count the strings without seeing them.

Start with a list anyway, and build it one character at a time. Take every valid string of one length and add a character at the end.

- A 0 can go after anything. It never makes two 1s touch.
- A 1 can go only after a 0.

The picture below does this for the first example, where `n` is 5. Blue strings end in 0 and orange ones end in 1. Watch the last column: only the blue strings take a 1, and the other boxes are crossed out.

<figure data-figure="grow"></figure>

No valid string is missed. Cut the last character off a valid string, and what is left is a valid string one shorter. So it was already in the list, and it was grown. No string appears twice, because it has only one shorter string it can come from.

The trouble is the size of the list. It grows about 1.62 times with each character. Length 20 has 17,711 strings, and length 42 has 701,408,733. Each one costs up to `n` characters to copy and store. That is O(n · 1.62ⁿ) time and the same space.

## Roll two counts forward

Look again at what each step used. It never read a whole string, only its last character. So all the strings that end in 0 behave alike, and so do all those that end in 1. We can keep how many there are of each and drop the strings.

Two rules carry the counts to the next length:

- **Ends in 0:** a 0 was added to any valid string. The new count is the sum of both old counts.
- **Ends in 1:** a 1 was added to a string ending in 0. The new count is the old ending-in-0 count.

The picture below fills in the two counts, one cell at a time. Watch the pink cells, which are the counts being read. The top cell reads two, and the bottom cell reads one.

<figure data-figure="two-counts"></figure>

The counts are the sizes of the blue and orange groups from the first picture. Building each answer from smaller answers like this is called dynamic programming. The totals 2, 3, 5, 8, 13 are Fibonacci numbers, since each new total is the sum of the two before it.

### Why it's correct

Every valid string ends in 0 or in 1, never both. So the two counts together cover each string exactly once. Length 1 has one string of each kind, so both counts start at 1. From there, each step adds a character in every way that is allowed.

Two slips are common. Both new counts must read the old ones. If you overwrite the ending-in-0 count first, the ending-in-1 count copies the wrong number. On `n = 2` that returns 4, and the answer is 3.

The other slip is the modulo. Length 43 is the first whose count passes 10^9 + 7. Without the remainder the code returns 1,134,903,170, and the answer is 134,903,163. Taking the remainder at every step is safe, because the counts are only ever added. It also keeps the numbers small.

### Cost

The loop runs once for each length from 2 to `n`, and each pass does one addition. That is O(n) time. Only two counts are kept, so the space is O(1).
