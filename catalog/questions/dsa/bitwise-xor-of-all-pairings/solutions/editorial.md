## Build every pair

Loop over every number of the first array and every number of the second array. XOR each pair's result into one running answer. This is correct and easy to check by hand. But the number of pairs is the product of the two lengths, which can reach about 10 billion with both arrays near 100,000 numbers. That is far more steps than the time limit allows.

## Count the survivors

Take one number `a` from the first array. It is paired with every number of the second array, so it is XORed in once for each of them. XORing a value an even number of times cancels it out. An odd number of times leaves it. So `a` survives only when the second array has an odd length. The same holds for each number of the second array, which survives only when the first array has an odd length.

So the answer is the XOR of the first array, if the second length is odd, combined with the XOR of the second array, if the first length is odd. This takes O(n + m) time and O(1) space.

Walk through `[4, 6, 1]` and `[9]`. The pairs give 13, 15 and 8, and their XOR is 10. The formula reaches the same answer directly. The second array has length 1, which is odd, so the XOR of the first array, 4 XOR 6 XOR 1 = 3, survives. The first array has length 3, which is odd, so the 9 survives too. Then 3 XOR 9 is 10.
