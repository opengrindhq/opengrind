## Split into revisions and pad

A version looks like text, but its revisions are numbers. Is `4.9.1` older than `4.10`? As numbers, 9 is smaller than 10, so yes.

Text says the opposite. It is compared one character at a time, and the character 9 comes after the character 1. The picture below runs that wrong version. It returns 1 where the answer is -1.

<figure data-figure="as-text"></figure>

So cut both versions at the dots and turn every piece into a number. That also settles leading zeros, because `02` and `2` become the same number.

One problem is left: the lists may differ in length. A missing revision counts as zero, so add zeros to the shorter list until the lengths match. Now every revision has a partner. Compare the pairs from left to right.

The picture below runs the fourth example, `10.02` and `10.2.0.3`. Watch the added zeros: the first one ties, and the second one decides.

<figure data-figure="padded-lists"></figure>

### Why it is correct

The lists hold the values the task compares, in the same order. Revisions to the left matter more. So the first pair that differs settles the answer, and nothing after it can change it. If no pair differs, the versions are equal.

The zeros are needed. Without them, most languages call a longer list larger when the shared part is equal. On `1.0.0` and `1` that returns 1, but the answer is 0.

### Cost

Let `n` be the length of both strings together. Cutting, converting and comparing each take O(n) time. The lists take O(n) space.

## Two pointers, one revision at a time

The lists hold every revision, but each step looks at only one pair. An equal pair is never needed again. So read each pair straight from the strings, compare it, and forget it.

First, read one number without cutting the string. Start at 0. For each digit, multiply the number by 10 and add the digit. Stop at a dot or at the end of the string.

The picture below reads `4.9.1` and `4.10` this way. Watch the 1 in version2: it becomes 10 only when the next digit arrives.

<figure data-figure="read-digits"></figure>

Now keep one position in each string, `i` and `j`. Each step reads one revision from both, and moves both positions past the dot. If the numbers differ, return the answer. This is the two pointers technique, with one pointer in each string.

A version that has run out needs no special case. There are no digits to read, so its number stays 0. That is what a missing revision should count as.

The picture below runs the fourth example again. The braces show the revision read from each string.

<figure data-figure="in-step"></figure>

### Why it is correct

Every step reads the same pair of numbers that the padded lists held at that place. So the first difference is found at the same place, with the same answer.

### Two traps

**Stopping when the shorter version ends.** The rest of the longer one can still hold a revision above zero. On `1.0` and `1.0.0.1`, stopping early returns 0, but the answer is -1. So the loop runs while either string has characters left.

**Staying on the dot.** After a revision, step past the dot. Otherwise the next read starts on the dot, finds no digits, and gives 0 forever.

### Cost

Each character is read at most once, so this is O(n) time. The code keeps two positions and two numbers, however long the strings are. That is O(1) space.
