## Find the last digit that is not nine

Add one to the last digit, and it may trigger a chain. A digit below nine takes the one and stops the change. A nine turns to zero and passes the change to the node before it. So the change lands on the last digit that is not nine, and every nine after it becomes zero.

A linked list cannot be walked backwards, so the solution remembers that node during a single pass. Put a dummy node in front of the head, so the rule also covers the case where every digit is nine. Walk the whole list, and each time a node is not nine, remember it.

Then add one to the remembered node, and set every node after it to zero.

If the remembered node is the dummy, every digit was nine, and the dummy now holds the new leading one. Otherwise the dummy still holds zero and is dropped.

Take the list `[4, 3, 9]`. The dummy holds 0 and is not nine, so it is remembered. Node 4 is not nine, so it is remembered. Node 3 is not nine, so it is remembered. Node 9 is nine, so it is skipped. The last remembered node is 3. It becomes 4, and the node after it, 9, becomes 0. The answer is `[4, 4, 0]`, which is the number 440.

The walk visits each node once, so the time is O(n) for `n` digits, with O(1) extra space.
