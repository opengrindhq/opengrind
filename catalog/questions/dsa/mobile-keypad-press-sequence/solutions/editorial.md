## Search the keys for each letter

The phone's keys are arranged by digit, but the word gives us letters. So for each letter we need two things: which key holds it, and how many times to press.

The simplest way is to look. Check key 2, then key 3, and so on, until one holds the letter. That key is the digit. The letter's place on the key is the number of presses: first is one press, second is two.

Code usually counts places from 0, so the number of presses is the place plus 1.

The picture below types the third example, `zoo`. Watch the grey rows, which are the keys checked for nothing.

<figure data-figure="search"></figure>

It is correct, because every letter sits on exactly one key. But the same search runs again for a letter we have already found. The second `o` costs as much as the first. A word of 3,000 `z`s goes past all 26 letters 3,000 times, which is 78,000 letters checked.

The alphabet never grows, so each search is at most 26 letters. For a word of `n` letters that is still O(n) time. The pieces we write take O(n) space.

## Lookup table of presses

A letter's presses depend only on the keypad, never on the word. So we can work out all 26 answers once, before reading the word.

Go through the keys in order. On each key, the first letter gets the digit once, the next gets it twice, and so on. Store each result under its letter. This is called a lookup table: a store where each letter leads straight to its digits.

The picture below fills the table, one key at a time. Watch what changes at key 7.

<figure data-figure="fill"></figure>

Now typing a word is easy. Look up each letter and write what the table says. The picture below does this for `zoo`.

<figure data-figure="read"></figure>

### Why it's correct

Every letter from `a` to `z` is on one key, so it gets exactly one entry. The entry is its key's digit, repeated once for each place up to the letter. That is the rule in the question. Reading the word from left to right keeps the pieces in order.

The trap is to skip the keypad and use arithmetic. It is tempting to say that every key has three letters, so the key is the letter's position in the alphabet divided by 3. Keys 7 and 9 have four. On `pqrs` that shortcut types `s` as one press of 8, when it should be four presses of 7. Every letter after `s` is wrong too.

### Cost

Filling the table takes 26 steps, whatever the word is. Then each letter takes one look and writes at most four digits, so this is O(n) time for `n` letters. The search was O(n) too, but it did up to 26 checks for each letter where this does one.

The table has 26 entries and never grows. The result holds at most 4 digits for each letter, so the space is O(n).
