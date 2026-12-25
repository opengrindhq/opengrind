## Count the penalty for every closing hour

Closing late wastes quiet hours. Closing early turns customers away. One closing hour has to balance the two, and the string doesn't show which.

The simplest way is to try them all. For each closing hour, count the open hours with no customer and the closed hours with one. Their sum is the penalty.

The picture below does this for the first example, `NYYNN`. Each row is one closing hour. An hour that costs something is red, so the penalty is the number of red hours in the row.

<figure data-figure="every-closing-hour"></figure>

It is correct, because no closing hour is skipped. But a string of 100,000 hours has 100,001 closing hours, and each one reads the whole string. That is about 10 billion looks. The time is O(n²), which is too slow, and the space is O(1).

## Move the closing time one hour at a time

Compare two neighbouring rows of that picture. Closing one hour later opens one more hour. Every other hour stays as it was, open or closed, so it costs the same as before.

<figure data-figure="one-hour-later"></figure>

So only the hour that opens matters:

- **It has a customer.** They were turned away, and now they are served. The penalty drops by 1.
- **It is quiet.** It cost nothing while closed, and now it is open for nobody. The penalty rises by 1.

There is no need to count a row again. Each penalty comes from the one before it, with one addition or subtraction.

The first penalty is for closing at hour 0. The shop never opens, so it is the number of customers. From there, one pass over the hours gives all the others. A value carried along like this is called a running total.

In the picture below, watch the red hours and the new penalty at each step. They always agree.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

The pass meets every closing hour from 0 to `n`, and each penalty is exact. So the lowest one it sees is the lowest there is.

The first step also shows why we can't stop when the penalty rises. It goes from 2 up to 3, and the best hour is still ahead.

### The tie

Two closing hours can cost the same, and the question wants the earlier one. So a new hour replaces the best only when its penalty is strictly lower. With "lower or equal", a later hour takes over. The picture below shows that slip on the second example, `YNYN`.

<figure data-figure="later-tie"></figure>

### Closing after the last customer

It is tempting to stay open until the last customer has come. On `NNNY` that serves the one customer, but costs three quiet hours. Never opening costs only 1, so the answer is 0.

### Cost

One pass counts the customers and one pass moves the closing time. Each hour takes constant work, so the time is O(n). We keep the penalty, the best penalty and its hour, so the extra space is O(1).
