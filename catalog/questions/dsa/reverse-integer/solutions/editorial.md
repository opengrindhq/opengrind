## Peel digits and rebuild

Work on the absolute value. Each round, take its last digit with a remainder after dividing by 10, add that digit to the end of the answer, and divide the number by 10. When no digits are left, put the sign back.

The answer is built as a plain number, so each round multiplies it by 10 and adds a digit. Checking the 32-bit range at the very end is not enough in a language with fixed-size integers, because an intermediate value can overflow first. The C++ and Java versions use a wider integer for the build, so no step overflows. The last check then decides whether to return the answer or 0.

Take `4069`:

| input | digit taken | answer so far |
|---|---|---|
| 4069 | 9 | 9 |
| 406 | 6 | 96 |
| 40 | 0 | 960 |
| 4 | 4 | 9604 |

The answer is `9604`. For `-5070`, the same walk gives `705`, and the sign gives `-705`. The trailing zero disappears on its own, because it is added first and ends up in front.

The loop runs once per digit, so the time is O(log |x|), and it uses O(1) space.
