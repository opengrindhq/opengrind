## Try every run

Start a run at each position. Extend it one number at a time, and after each step compare its total with the best seen so far. Every run is checked, so the answer is always right. The cost is one run for every pair of positions: about 5 billion runs for 100,000 numbers. Time is O(n^2) and space is O(1).

## Keep the best run ending here

Walk left to right and keep one number: the best total of a run that ends at the current value. A run that ends here can do one of two things. It can extend the best run that ended at the value before, or it can start fresh at this value. Take whichever total is larger. Then compare that total with the best total seen so far.

The reason a fresh start is sometimes right is simple. If the best run that ended before is negative, adding it to anything later only lowers the total. So that run is dropped. Time is O(n) and space is O(1).

Walk through `[6, -2, 4, -9, 5]`. The first value starts both numbers at 6. At -2, extending gives 4 and starting fresh gives -2, so the run ending here is 4, and the best stays 6. At 4, extending gives 8, which beats 4, so the run is 8 and the best becomes 8. At -9, extending gives -1 and starting fresh gives -9, so the run is -1, and the best stays 8. At 5, extending gives 4 and starting fresh gives 5, so the run is 5, and the best stays 8. The answer is 8, the run 6, -2, 4.
