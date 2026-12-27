## Keep only the two ends of the product

We must describe a number that is far too long to hold. The product of 1 to 10,000 has 35,660 digits.

The direct way is to multiply it all out, then remove the zeros and cut the text. It is correct. But every multiplication goes over all the digits built so far, and they keep growing. That is hundreds of millions of digit steps for the longest range. In C++ you would also have to write the big-number arithmetic yourself.

Look at what the short form asks for. The picture below takes one product apart.

<figure data-figure="two-ends"></figure>

We need the zeros, the first five digits, the last five, and how many digits there are. Each can be kept in a small number while we go through the range.

### The zeros

A zero at the end is a factor of ten, and ten is 2 × 5. So take every 2 and every 5 out of each number and count them. Watch 15 below: its 5 pairs with a 2 from another number.

<figure data-figure="pairs"></figure>

The smaller count is the number of zeros, because each ten uses one of each. Don't assume the 5s are always fewer. The range from 5 to 5 has a 5 and no 2, so it has no zero.

### The first digits and the length

Dividing by ten moves the point and changes no digit. So keep the product as a decimal below ten, and count the tens set aside.

<figure data-figure="size-as-decimal"></figure>

The product has one digit more than the tens set aside. Take off the zeros and we know how many digits are left. If ten or fewer are left, multiply the leftovers and the spare 2s or 5s exactly, and write every digit.

Otherwise the first five digits of the decimal are the ones we need. Cut them, don't round: rounding gives a wrong fifth digit on the test `whole-range`. The decimal carries a tiny error, which you can see in the picture. It sits far behind the fifth digit. The code adds a millionth before cutting, in case the error is just below a whole number. On a few ranges that does harm. For 5098 to 5147 the decimal × 10,000 is about 29785.9999999, so the answer starts `29785`, but the millionth tips it to `29786`. Cutting without it gives the right digits there.

### The last digits

Now multiply the leftovers, without their 2s and 5s, and keep only the last five digits each time. The picture sets that beside the whole number.

<figure data-figure="last-five"></figure>

What we drop is whole hundred-thousands, so it can never change the last five digits. This is the remainder after dividing by 100,000. Two things are easy to forget. Multiply the spare 2s or 5s back in, or `twenty-factorial` fails. And write all five digits, even when the first is 0: the range 1 to 18 ends in `05728`.

### Exactly ten digits

The numbers from 4 to 16 leave exactly ten digits. The picture shows what happens when we use the dots there.

<figure data-figure="dots-too-soon"></figure>

The rule says more than ten, so the test must be `digits <= 10` for writing them all.

### Cost

We go through the range twice. For each number, taking out its 2s and 5s takes at most about log `right` divisions. So the time is O((right − left) × log right). We keep only a few numbers, so it is O(1) space.
