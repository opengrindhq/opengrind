## Turn each list into a number and multiply

Two numbers would be easy to multiply. Here each one is spread over a list, one digit to a node.

So put each number back together first. Every node read makes the number so far ten times bigger, then adds its digit. Then multiply the two numbers, and write each digit of the product into a node.

The picture below reads `123`. Watch the earlier digits move left as each new one arrives.

<figure data-figure="read-number"></figure>

This is correct when whole numbers can be any size. Python, Java and JavaScript have such numbers. C++ has none, so its code brings a small one. An ordinary 64-bit integer runs out at about 19 digits, and a list here can hold 100.

It isn't as cheap as it looks. Each node read goes over the whole number so far, and so does the multiplying. With `N` and `M` nodes, that is up to O((N + M)²) time. The numbers take O(N + M) space.

## Digit by digit, then carry

A product of two single digits is at most 81, so it fits in any integer. The only question is where each product belongs.

Call the number of nodes after a digit its **place**. A digit in place 2 counts hundreds, as if two zeros followed it. Multiply it by a digit in place 1, and three zeros follow the product. So **a product goes in the place you get by adding the places of its two digits.** No other digit matters.

For lists this short, that is no less work. What it saves is the need for huge numbers.

Give the answer one column for each place. The picture below adds every product of `123` and `45` into its column. Watch place 2, where two products first meet.

<figure data-figure="pairs"></figure>

The columns hold 4, 13, 22 and 15. That is 4000 + 1300 + 220 + 15 = 5535, so the value is right. Now each place needs a single digit. Go from place 0 to the left. Add the carry to what the column holds, keep the last digit of that total, and carry the rest.

<figure data-figure="carry"></figure>

The digits come out last one first, and the list must start with the first one. So put each new node in front of the old head.

<figure data-figure="build"></figure>

This is long multiplication, as taught at school, with all the carrying left to the end.

### Why it's correct

Every digit of one list meets every digit of the other once, and each product is counted in its own place. Carrying swaps ten of one place for one of the next, so the value never changes. A number of `N` digits times one of `M` digits has at most `N + M` digits. So `N + M` columns are always enough, and the last one never carries out.

Stopping at the length of the longer list fails on `999 × 999`:

<figure data-figure="too-short"></figure>

Leading zeros get no node, but one digit must stay. Watch `503 × 0` when nothing stops the code:

<figure data-figure="no-digit-left"></figure>

### Cost

There are `N × M` pairs of digits, each with a few small steps, so the time is O(N × M). For two lists of 100 nodes, that is 10,000 products. Carrying is one pass over `N + M` columns, which adds less. The columns, their digits and the answer take O(N + M) space.
