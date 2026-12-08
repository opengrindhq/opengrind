## Write the digits, then repeat the digit sum

Replace each letter with its alphabet position, `a` as 1 through `z` as 26, and write those numbers one after another. A letter such as `z` contributes the two digits `2` and `6`. The result is a long string of digits, and it can be up to 200 digits long, which no fixed-size integer type can hold. So the code keeps it as text.

Add up the digits of that text. That is the first pass. Each further pass takes the digits of the previous total and adds them up again. Do this `k - 1` more times, since the first pass is already done.

On `s = "hello"` with `k = 2`:

| Letter | Position | Written |
|---|---|---|
| h | 8 | 8 |
| e | 5 | 5 |
| l | 12 | 12 |
| l | 12 | 12 |
| o | 15 | 15 |

The text is `85121215`. Its digits add up to 25, the first pass. The second pass adds the digits of 25 to get 7. The answer is 7.

The walk does one digit sum per pass over at most 200 digits, and at most 10 passes. Building the text and summing its digits takes O(n) time, and the text takes O(n) space.
