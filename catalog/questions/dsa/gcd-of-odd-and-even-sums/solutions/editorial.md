## Add the numbers one by one

The question is really two small jobs: build two sums, then find the largest number that divides both. Start by doing exactly what it says.

Counting from `i = 1`, the i-th odd number is `2 * i - 1` and the i-th even number is `2 * i`. One loop can add both.

The picture below runs that loop on the second example, with each number drawn as that many blocks. Watch the shape each sum makes.

<figure data-figure="add-up"></figure>

Then we need the greatest common divisor, or gcd. The usual tool is Euclid's algorithm. Replace the pair `a, b` with `b` and the remainder of `a ÷ b`, and repeat until `b` is 0. The gcd is then in `a`. The next part shows why this works.

The adding loop takes one pass for each `i`, so this is O(n) time. It keeps a few numbers, so it is O(1) space. A million passes are fine here, but the shapes show that we don't need them.

## Closed forms and a Euclid loop

Each odd number wraps around the old square and makes the next one. So `n` odd numbers fill a square with `n` rows of `n`, which is `n * n` blocks.

The even shape also has `n` rows, but it is one column wider. So the even sum is `n * (n + 1)`. A formula like these, with no loop, is called a closed form.

Now run Euclid's algorithm on the two sums. The picture below shows what each remainder is on the shapes.

<figure data-figure="shrink-pair"></figure>

### Why the gcd never changes

Say a number divides both `a` and `b`. Take copies of `b` out of `a`, and what remains is still divisible by it. It works the other way too: a number that divides `b` and the remainder also divides `a`. So both pairs have the same common divisors, and the same largest one.

### Why the answer is n

Taking the square out of the rectangle leaves one column of `n` blocks. That column fits the square exactly, because the square is `n` such columns. So the loop always ends on `n`, and `return n` alone would pass every test.

In an interview, say why before you write that line. Divide both sums by `n`, and `n` and `n + 1` are left. Numbers next to each other share no divisor above 1, so `n` is the whole gcd.

### The traps

Start the odd numbers at 1, not 0. With `n = 5`, adding 0, 2, 4, 6 and 8 gives 20 instead of 25. The gcd of 20 and 30 is 10, but the answer is 5. An even `n` hides this mistake: the wrong sums still give `n`.

In C++ and Java, use 64-bit integers for the sums. With `n = 1000000`, each is about a trillion, far past the 32-bit limit of about 2 billion.

### Cost

Each sum takes one multiplication. Euclid's loop can take O(log n) passes on other pairs of numbers, but here it needs at most three. So this is O(1) time and O(1) space.
