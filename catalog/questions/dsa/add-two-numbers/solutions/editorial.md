## Add digit pairs in one pass

The numbers can be far bigger than an integer type can hold. A list may have 100 digits, and a 64-bit integer stops at about 19. So turning each list into an integer, adding, and turning the sum back overflows in most languages. We have to add digit by digit.

You already know how, from adding on paper. Start at the ones column and add its digits. If the total is ten or more, write its ones digit and carry the tens digit into the next column. Then move on to the tens, and so on.

Paper addition has to start at the right-hand end. These lists already start there: the first node is the ones digit. So both lists can be walked from their heads, and each carry is known just before the column that needs it.

At each step, add up to three things: the digit from `l1`, the digit from `l2`, and the `carry`. A list that has ended adds nothing. Write the ones digit of `total` as a new node, and keep its tens digit as the next `carry`.

The picture below adds 976 and 81, one column at a time. Watch two places. In the hundreds column `l2` has already ended. In the thousands column both lists have, and only the carry is left.

<figure data-figure="columns"></figure>

New nodes go on the end of the answer, so the code keeps a pointer, `tail`, on its last node. At first there is no last node. A spare node, `dummy`, stands in front so that the first digit is linked like every other. The answer starts at `dummy.next`.

### Why it is right

Every column gets both its digits and the carry from the column below. Its total is written as one digit, and the ten left over moves up as 1 in the next column, where it is worth the same. So no part of the sum is lost.

The carry is never more than 1. The largest total is 9 + 9 + 1 = 19.

### The traps

The loop must run while `l1` has a node, or `l2` has a node, or `carry` is not zero. Leaving out any part loses digits.

Leave out the carry, and the last digit can go missing. The picture below shows it on the hidden test `final-carry-trap`, 99 plus 99.

<figure data-figure="carry-lost"></figure>

Stop when the shorter list ends, and the rest of the longer one is lost. On `uneven-trap`, 1 plus 999 gives 10 when the answer is 1000.

Forget to add the carry into the next column, and `carry-chain-trap` fails: 99 plus 1 gives 90.

### The cost

Say the lists have m and n nodes. Each step moves past one node of every list that still has one, and a last carry adds at most one more step. So the time is O(max(m, n)).

The answer has at most max(m, n) + 1 nodes, which is O(max(m, n)) space. Beyond the answer there are only the spare node and a few variables, so the extra space is O(1).
