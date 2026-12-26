## Apply both formulas

The formulas are given, so the sums are easy. What goes wrong is the order of the Fahrenheit sums, or a change made to a number just before returning it.

### The slow way

Suppose we could only count. Start at freezing, where all three numbers are known: 0, 273.15 and 32. Then climb by a hundredth of a Celsius degree at a time. Each small step adds 0.01 to Kelvin and 0.018 to Fahrenheit.

That works, but 1000 degrees takes 100,000 steps. Every step adds the same amount, so one multiplication does them all.

### Where the numbers come from

**Two scales can differ in two ways: the size of a degree, and the number they give to freezing water.** The size needs a multiplication, and the start needs an addition.

The picture below reads the same two marks on each scale. Watch how many degrees each scale counts between them.

<figure data-figure="scales"></figure>

Kelvin degrees are as big as Celsius ones, so Kelvin needs only an addition. Fahrenheit degrees are smaller, so it needs both.

### The sums

The picture below works out the first example, 25 degrees. Each number is the scale's start plus its climb from freezing. Watch the last two steps: the Fahrenheit climb is multiplied before the 32 is added.

<figure data-figure="climb"></figure>

### Why it's correct

Every degree on one scale has the same size, all the way up. So a temperature is always its start plus its climb. The Kelvin climb is `celsius` itself, and the Fahrenheit climb is `celsius * 1.8`. That holds for every input, and at 0 the climb is 0, so the answer is `[273.15, 32]`.

The multiplication comes first. The 32 is already in Fahrenheit degrees, so it must not be scaled. Adding it first gives (25 + 32) × 1.8 = 102.6 for the first example, instead of 77.

### The trap: a tidier number

The input has two decimal places, so it is tempting to return two as well. But multiplying by 1.8 can make a third one. The picture below shows this on the test `odd-cents`, 13.37 degrees.

<figure data-figure="cut-short"></figure>

Rounding to two places can move this Fahrenheit number by up to 0.004, and only 0.00001 is accepted. Rounding to three would pass, but it gains nothing. So return the number as it comes out.

A computer's decimals are not perfectly exact either. For 101.5 degrees, Python gives 214.70000000000002. That is far inside the accepted error, so it needs no repair.

### Cost

Two additions and one multiplication, whatever the input: O(1) time and O(1) space. Nothing can be faster than a fixed number of sums. Against counting, it saves up to 100,000 steps.
