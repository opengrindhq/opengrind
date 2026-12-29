## Check every window of up to nine digits

A string of 100,000 digits has about 5 billion substrings. And for one number, such as 5012, it isn't clear how to tell whether it is `N × (N + 1)`. So there are two things to settle: how many substrings we must read, and how to test one value quickly.

### Count the substrings

The rule about nine digits settles the first. From each start there are at most nine substrings, one for each length. We call each one a window. For 100,000 digits that is at most 900,000 windows, so we can read them all.

Reading them is cheap too. Fix the start and move the end one digit at a time. The new value is the old one times 10, plus the new digit.

### Test one value

The direct test tries `N = 1, 2, 3` and so on, until `N × (N + 1)` reaches the value. A nine-digit value can take more than 31,000 tries. Over 900,000 windows, that is billions of tries.

A picture gives a faster test. Watch the hole in the middle.

<figure data-figure="four-rectangles"></figure>

So a value `v` is pronic exactly when `4v + 1` is a square number, one that is an integer times itself. A square number is also called a perfect square.

That takes one square root. Round it to an integer, multiply it by itself, and compare. For 12 we get 49, and 7 × 7 is 49. For 13 we get 53, which falls between 7 × 7 and 8 × 8, so 13 is not pronic.

### Put them together

The picture below runs this on `5012`. Watch the row that begins with the zero, and the test that ends the run.

<figure data-figure="windows"></figure>

A window that reads as 0 needs its own check. 0 is 0 × 1, and `4 × 0 + 1` is 1 × 1, so the test would accept it. The rule says 0 doesn't count, so we skip it before the test.

### Why it's correct

The two loops visit each start with each allowed length, so no window that counts is missed. The test is never wrong in either direction, as the four rectangles show. We stop early only when a pronic value is found, and one is enough.

### The trap: one digit too many

A loop bound that is off by one reads ten digits. The picture below runs that mistake on `3384388800`.

<figure data-figure="tenth-digit"></figure>

Size matters at nine digits as well. `4v + 1` can reach almost 4 billion, and a signed 32-bit integer stops near 2.1 billion. In C++ and Java, use a 64-bit type. On `995118570` a 32-bit version returns false, but the answer is true.

### Cost

With `n` digits there are at most `9n` windows. Each takes one multiplication, one addition and one square root. So the time is O(n). We keep only a few numbers, so the space is O(1).
