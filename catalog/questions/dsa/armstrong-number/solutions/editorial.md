## Count the digits, then add each digit's power

The exponent isn't fixed. It's the number of digits in the number. So first turn the number into its digits and count them to get `k`.

Then raise each digit to the power `k` and add the results. If the total equals the number, the answer is true. Otherwise it's false.

The number has at most 10 digits, so the work is a handful of multiplications. In terms of the digit count `d`, that's O(d^2) time and O(d) space, which is effectively constant for this limit.

Take 370 as the walk-through. It has 3 digits, so `k` is 3. The digits are 3, 7 and 0. Their cubes are 27, 343 and 0. The total is 27 + 343 + 0 = 370, which is the number itself, so the answer is true.

Two details trip people up. A single digit is raised to the power 1, so every number from 1 to 9 is an Armstrong number. And the total can pass the 32-bit limit for large inputs. For example, 999999999 has nine digits, and nine digits raised to the ninth power add up to more than 3 billion. Keep the total in a 64-bit integer.
