## Walk down, then back up

Think of the series as two halves. The first half steps down from N by K, one value at a time, and it ends at the first value that is zero or negative. The second half starts from that bottom value and steps up by K, ending when it reaches N.

One function can do both halves with a flag. It writes the current value. If it is going down and the value is still positive, it calls itself with the value minus K and the flag still set. If it is going down and the value is zero or negative, it calls itself with the value plus K and the flag turned off, because the climb has started. If it is going up and the value has passed N, it stops. Otherwise it writes the value and calls itself with the value plus K.

Take N = 11 and K = 4. Start at 11 going down and write it. It is positive, so move to 7 and write it. Then 3, also positive, so write it. Then -1: write it, and since it is not positive, the climb starts from -1 + 4 = 3. Write 3, then 7, then 11. The next value, 15, is past N, so the walk stops. The output is 11, 7, 3, -1, 3, 7, 11.

Each call writes one value. The output has 2 times ceil(N / K) + 1 values, so the time is O(N / K), and the output takes the same space. The calls also nest as deep as the output is long. For K = 1 that is about 6,000 levels, so the Python version raises the recursion limit first.
