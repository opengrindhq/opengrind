## Swap the last digit with the chosen even digit

The number is odd because its last digit is odd. To make it even, the one swap must bring an even digit to the end. What's hard is choosing which even digit to bring.

### Try every even digit

The direct way is to try them all. Swap each even digit with the last digit, build the number that gives, and keep the largest.

It is correct, because no useful swap is skipped. But a string of n digits can hold almost n even ones, and each result takes n steps to build and compare. That is O(n²) time. For 100,000 digits it is about 10 billion steps, far too slow.

### Look at where the last digit lands

Every such swap does two things. The even digit goes to the end, where it counts least. The last digit lands where the even digit stood, further left, where it counts more. So first ask what the last digit does to the position it lands on.

If the even digit there is smaller than the last digit, that position goes up. The earliest position we can raise gives the largest number.

The picture below runs this on `54927`. Watch where the scan stops, and which digits it never reads.

<figure data-figure="raise"></figure>

### When nothing can be raised

Sometimes every even digit is larger than the last digit. Then any swap lowers the number. We still have to make one, so lower the position that counts least: the one under the rightmost even digit. A second scan, from the right, finds it.

The picture below runs both scans on `4921`. Compare the two blue digits at the end of the first scan.

<figure data-figure="lower"></figure>

The second scan steps past odd digits too. On `3857` it passes the 5 and takes the 8, giving `3758`.

If there is no even digit at all, as in `7` or `13579`, neither scan finds one. Return `"-1"`.

### Why no other swap is better

Take two even digits at different positions. Their swaps give numbers that first differ at the earlier position. There, one swap puts the last digit, and the other leaves the even digit alone.

So if the last digit is larger, the earlier swap wins. If it is smaller, the later swap wins. The last digit and the even digit are never equal, because the last digit is odd. That also means any swap that raises a position beats any swap that lowers one.

Choosing by one rule, and never going back, is called a greedy method.

### The tempting mistake

It feels natural to send the largest even digit to the end. The picture below does that on `4921`.

<figure data-figure="largest-even"></figure>

A second near miss is to take the first even digit without comparing it to the last one. On `6081` that moves the 6 and gives `1086`. The 0 is the digit to move, and it gives `6180`.

### Cost

Each scan reads each digit at most once, so this takes O(n) time. The copy we swap in takes O(n) space.
