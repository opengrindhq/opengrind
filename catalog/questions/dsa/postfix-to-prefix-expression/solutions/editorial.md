## Join finished pieces

A letter reads the same in both forms. The work is in moving each operator in front of its two operands. An operand can be a long piece of its own: in `ab+c*`, the left operand of `*` is all of `ab+`.

One operator is easy: `ab+` becomes `+ab`. After that, `+ab` is a finished piece, and a later operator can use it whole.

So read the expression once, from left to right, and keep the finished pieces that still wait for an operator:

1. A letter is a finished piece. It goes on top of a pile.
2. An operator takes the two pieces on top. It writes itself, then the lower piece, then the top one.
3. The joined piece goes on top.

A pile where you add and take only at the top is called a stack. The picture below runs this on `ab+c*`. Watch `+ab`: it waits as one piece until `*` takes it.

<figure data-figure="join"></figure>

### Why it is correct

An operator comes right after its right operand, so that piece was finished last and is on top. The left operand ended just before the right one began, so it is directly below. Everything lower belongs to a later operator.

At the end, every operator has joined its two pieces. One piece is left, and it is the whole expression. A single letter is that piece from the start.

### The trap

The first piece you take off is the right operand. The picture below writes it first, on `ab-`.

<figure data-figure="swapped"></figure>

### Cost

Every join copies both of its pieces into a new one. In `ab+c+d+`, the letter `a` is copied by every operator. With 99,999 characters in that shape, the joins copy about 2.5 billion characters. That is O(n²) time. Copying is fast, so it still finishes at this size, but twice the length means four times the work. The waiting pieces together never hold more than the characters read, so the space is O(n).

## Link operators to operands, then write in prefix order

The scan already knows everything we need: which two pieces belong to each operator. The copying is the only waste. So make no pieces. Note where each one ends.

A piece is one letter, or it ends with its operator. So the position of its last character can stand for the whole piece. Now the stack holds positions. An operator takes two of them, notes them as its right and left operands, and leaves its own position. Watch position 2 below: it stands for all of `ab+`.

<figure data-figure="link"></figure>

Then write the answer from those links. Start at the last operator, which joins the whole expression. Prefix order is the operator, then its whole left operand, then its whole right operand. This order is called preorder.

A second stack holds what is still to be written. After writing an operator, put its right operand on the stack first and its left one on top. In the picture below, watch `c`: it waits at the bottom until `+`, `a` and `b` are written.

<figure data-figure="write"></figure>

### Why it is correct

The scan picks the same two operands as before, so the links are right. In the walk, the left operand is on top of the right one. Anything it adds goes on top too, so the right operand waits until the whole left piece is written.

A function that calls itself for each operand also works on short input. If all the letters come first, the calls go about 50,000 deep. At their usual settings, some languages run out of room. The second stack avoids that.

### Cost

Each position is put on each stack once and taken off once, and each character is written once. That is O(n) time. The links and the two stacks take O(n) space.
