## Try every burst order

Choose any balloon to burst first. It collects its coins with the balloons still beside it, which at that moment are its neighbours in the row. Then solve the rest of the row the same way and keep the best total. Trying every choice at every step covers every order, so it is correct. But there are n! orders for n balloons, so it is far too slow at 300 balloons. It is fine for a handful.

## Choose the last balloon in each stretch

Pad the row with a 1 at each end. Those two never burst, so they act as walls. Now think about the stretch between two walls l and r that both stay in place. Pick the balloon i in that stretch that bursts last. At that moment only l, i and r are left around it, so it earns `value[l] * value[i] * value[r]` coins.

The balloons between l and i are burst before i, and their walls are l and i, which both stay until the end. The same holds for the balloons between i and r. So the best total for the stretch is the best for (l, i) plus the best for (i, r) plus the coins for i. Try every i and keep the largest.

On the first example, [2, 1, 4] padded is [1, 2, 1, 4, 1]. Bursting the 1 first gives 8, then the 2 gives 8 with its walls 1 and 4, then the 4 gives 4. The total is 20. The table finds that same best total from the shorter stretches up.

There are O(n²) stretches, each with up to n choices of last balloon, so the time is O(n³). At n = 300 that is a few million steps, and the table takes O(n²) space.
