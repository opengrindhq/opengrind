## Walk each number's digits in order

Go through nums from left to right. For each number, write its decimal digits onto the answer from left to right, then move to the next number. The answer ends up with every digit of every number, in the same order the numbers appeared, with each number's digits kept together.

The easy way to get the digits in reading order is to turn the number into its text form. The characters of that text are the digits, already in order. Convert each character back to a number as you add it.

Walk through example 1, nums = [40, 506]. The number 40 is written "40", so it adds 4 and then 0. The number 506 is written "506", so it adds 5, then 0, then 6. The answer is 4, 0, 5, 0, 6.

Each number has at most six digits, and there are at most 1000 numbers, so there are at most 6000 digits. The work is one step per digit: O(D) time, where D is the total number of digits. The answer itself takes O(D) space.

The main way to go wrong is to get the digits from the end of the number first, using remainders, and forget to reverse them. The answer then reads backwards inside each number. Check one two-digit number with different digits before you trust the code.
