## Keep the even numbers

Checking one number is easy. What can slip is the sign: the list also holds zero and negative numbers, and some of those are even.

A number is even when 2 divides it with nothing left over. In code, `x % 2` gives what is left over, called the remainder. So `x` is even exactly when `x % 2 == 0`.

The first idea is to copy every even number into a second list, then return its length. The picture below does that on the first example.

<figure data-figure="keep-evens"></figure>

It is correct. Every number is read once, and the second list holds exactly the even ones.

It takes O(n) time, one check for each number. It also takes O(n) extra space: when all 100,000 numbers are even, all of them are copied. Yet we never read a copy again. We only ask how many there are.

## Single pass count

If only the length matters, keep only the length. Start `count` at 0 and add 1 for each even number. Nothing is copied.

This works because each number is judged alone. Whether 8 is even doesn't depend on any other number, so we can check it, count it and forget it.

The picture below shows the same list with a number line under it. Start at 0 and take steps of 2, both right and left. Watch where 0, -2 and -5 fall on that line.

<figure data-figure="number-line"></figure>

### Why it is correct

The steps of 2 land on every even number and jump over every odd one. The pattern is the same on both sides of 0. So 0 is even, -2 is even, and the sign never needs a check of its own.

Each number is read exactly once, and the count grows exactly when that number is even. At the end it is the number of evens.

A version that also asks for `x > 0` breaks this. On `nums = [-2, 4]` it returns 1, but the answer is 2.

### The trap in the remainder

Some people look for odd numbers instead: skip `x` when `x % 2 == 1`, and count the rest. In Python that works, because `-5 % 2` is 1. In C++, Java and JavaScript `-5 % 2` is -1, so -5 is taken for even.

The picture below runs that version with the remainders those three languages give. Watch what happens at -5.

<figure data-figure="looks-for-one"></figure>

Comparing with 0 is safe in all four languages. An even number leaves 0 whatever its sign, and an odd number never does.

### Cost

Each of the `n` numbers takes one check, so the time is O(n). No method can do better, because a number you skip might be even. Only one counter is stored, so the extra space is O(1).
