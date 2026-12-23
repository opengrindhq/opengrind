A flower shop keeps its website sales in one table and its counter sales in another. We want one list with every sale from both.

These are the rows we follow to the end. Website sales are in one colour and counter sales in another.

<figure data-figure="shop-sales"></figure>

The hard part is what to do with rows that look the same. Nothing in the tables tells the three Rose sales apart, and the list still needs all three.

## Stack both lists with the columns named

### Step 1: see how a stack places values

We need the rows of one table under the rows of the other. In SQL, `UNION ALL` between two `SELECT`s does that.

The quick way to write the second half is `SELECT *`, since both tables hold the same three columns. Here is what it gives.

<figure data-figure="by-position"></figure>

The headings come from the first `SELECT` only. The second one just fills the places from left to right. SQLite accepts a price under `sold_on` without a word. Some databases refuse to mix text and numbers in one column, but none can notice two text columns that changed places.

### Step 2: name the columns in both halves

So we write the three names in both halves, in the same order. How each table stores its columns then stops mattering.

<figure data-figure="stacked"></figure>

This is the answer. Each half gives as many rows as its table holds. If one table is empty, its half adds no rows and the other half is untouched.

### Step 3: keep the word ALL

`UNION` without `ALL` looks like the same thing, and it is the usual mistake here. It stacks the rows, then removes every repeat.

<figure data-figure="merged-repeats"></figure>

It makes no difference which table a repeat comes from. Two of the Rose sales are both from the website, and `UNION` merges those too. Use it only when equal rows really are one thing written twice.

### Step 4: stack, don't join

Two tables often make people think of a join. A join answers another question: which rows of one table match rows of the other?

<figure data-figure="paired"></figure>

A join puts matching rows side by side. A stack puts all rows one under the other. If the counter table were empty, the join would return nothing, and the website sales would be lost.

### The whole query

```sql
SELECT sold_on, bouquet, price FROM florist_online
UNION ALL
SELECT sold_on, bouquet, price FROM florist_counter;
```

### In the interview

Say first how a repeated sale counts: every row is a sale, so nothing is merged. Then say that the two tables store their columns in different orders, so you will name them.

Test it on small tables:

- the same sale in both tables;
- the same sale twice in one table;
- one table with no rows, then both;
- a counter sale, to check that its day lands under `sold_on`.

No column can be NULL here, so there is no NULL case. If there were one, `UNION ALL` would keep the row as it is.

The query reads each table once and passes the rows on. No index helps, because every row comes back. `UNION` does more work: it has to sort or hash all the rows to find the repeats.

A mid-level answer names the columns and chooses `UNION ALL` for a reason. A senior answer also says what `UNION` would cost. It also asks for a sale id or a column naming the shop's channel, so that equal rows can be told apart later.

### Check yourself

- In step 1, why does Fern get a price as its day?
- In step 2, which `SELECT` decides the headings of the result?
- In step 3, how many Rose rows does `UNION` return, and why is that wrong here?
- In step 4, why are Daisy and Fern missing from the join?
- How many rows should come back when the counter table is empty?
