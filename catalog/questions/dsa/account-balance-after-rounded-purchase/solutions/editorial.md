## Find the right row of ten

Rounding feels like a choice between two numbers. A price of 22 lies between 20 and 30, and we want the nearer one. The hard part is a price that ends in 5, because it is equally near to both. The question sends that one up.

### Compare every multiple

The direct way is to try 0, 10, 20 and so on up to 100. Measure how far each one is from the price, and keep the nearest. On a tie, keep the larger. That is 11 distances for one price. It is correct and fast enough, because prices stop at 100. It is only more work, and more code, than the question needs.

### Put the prices in rows of ten

Write the prices in rows of ten, so that each row starts with a multiple of 10. Dropping the last digit of a price gives its row's number, and multiplying that by 10 gives the row's first number.

On its own, that always rounds down. We want it to round down for the left half of a row, white in the pictures, where the last digit is 0 to 4. The right half, 5 to 9, is grey. It should go to the next row first.

Adding 5 does exactly that. The left half stays in its row, and the right half crosses into the next.

The picture below runs this on the first example, a price of 22. Watch which row the orange steps end in.

<figure data-figure="round-down"></figure>

The next picture runs the second example, a price of 35. Now the steps cross into the next row.

<figure data-figure="halfway"></figure>

### Why it is correct

A price ending in 0 to 4 goes back to the start of its own row, at most 4 below it. The next multiple is at least 6 away. A price ending in 6 to 9 goes up by at most 4, for the same reason. A price ending in 5 goes up, which is the tie rule. Those are all ten digits, so no price is missed.

The ends need no special case. A price of 0 to 4 rounds to 0, and the balance stays 100. A price of 95 to 100 rounds to 100, and the balance is 0.

### The trap

It is tempting to divide by 10 and call the built-in `round`. In Python, that function sends a tie to the even number, so 2.5 becomes 2. The picture shows it on the test `quarter-half`, a price of 25.

<figure data-figure="built-in"></figure>

This slip is easy to miss, because all three examples still pass. For 35, the tie is between 3 and 4, and 4 happens to be even. So test 25 as well as 35.

### Cost

One addition, one division, one multiplication and one subtraction: O(1) time and O(1) space. Comparing the 11 multiples is O(1) too, so the gain is shorter code and a tie rule with no `if`.
