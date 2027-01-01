## Build a second list, then copy it back

The dividing is easy. Two smaller things go wrong here: changing the array while we still read it, and deciding which values become -1.

The careful first answer keeps reading and writing apart. Read each value of `arr`, work out its new value, and put that in a second list. When the list is full, copy it over `arr`.

The picture below runs the fourth example. Each step reads one blue value and adds one green one. The last step also copies the list back.

<figure data-figure="fill-second"></figure>

The copy matters. Writing `arr = result` in Python, Java or JavaScript only makes the name `arr` refer to the new list. The caller still holds the old array, unchanged. So we copy the values into `arr` itself.

This takes O(n) time, for two walks over n values. The second list holds n more values, so the extra space is O(n).

## Single pass with in-place update

Look at what each step above used: one value of `arr`, and nothing else. Once slot `i` has been divided, its old value is never read again.

So the new value can go straight into slot `i`. No second list is needed.

That leaves the -1 rule. The picture below lays the numbers out four to a row. A number's row is its quotient, the integer part after dividing by 4. Row 0 holds 0, 1, 2 and 3, and all four of them must become -1.

Step through it. Watch which row each value falls in, and the slot that is written.

<figure data-figure="write-back"></figure>

Each slot takes three moves: divide, test the quotient, write the result back.

### Why it's correct

Each slot is visited once, so no value is divided twice. Each new value depends only on the old value in the same slot. Writing slot `i` therefore can't spoil any later slot.

### The trap: testing the old value

It is tempting to ask whether the old value is 0, because the rule speaks of 0. But the rule is about the quotient. The picture below runs that version on the same example.

<figure data-figure="zero-test"></figure>

The 0 is caught, but the 3 is not: its quotient is 0, and that 0 stays in the array. The smallest case is `arr = [3, 4]`, where this version leaves `[0, 1]` and the answer is `[-1, 1]`.

### Cost

Each of the n slots takes the same small amount of work, so this is O(n) time. We can't do better, because every slot has to change. Only the current value and its quotient are kept, so the extra space is O(1).
