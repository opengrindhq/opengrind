## One district code per district

A registration number is made of independent choices: the series letters and the four-digit number can be picked freely. The district code needs care, because two districts cannot share one.

The allowed digits make `k * k` different two-digit codes, where `k` is the number of digits. Each district takes its own code, so the state can use at most `min(districts, k * k)` districts. Any district that gets a code can issue every combination of the rest: `letters * letters` series and `k * k * k * k` four-digit numbers.

So the answer is `min(districts, k * k) * letters * letters * k ** 4`.

Here is a walk through example 1: `districts = 3`, `letters = 2`, `digits = [1, 2]`. Here `k = 2`, so there are 4 codes and all 3 districts get one. The series give 2 x 2 = 4, and the four-digit numbers give 2 x 2 x 2 x 2 = 16. The answer is 3 x 4 x 16 = 192.

The method is a few multiplications, so it runs in O(1) time and O(1) space. Listing every registration number one by one would also give the right count, but it does far more work than this formula needs.

The cap is the part people miss. Without it, a state with 100 districts and only 3 digits would be counted as if it had 100 codes, but 3 digits make only 9 codes.
