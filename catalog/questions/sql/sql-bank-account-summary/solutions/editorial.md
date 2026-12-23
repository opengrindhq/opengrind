A credit scheme keeps its wallets in one table and the payments between them in another. We want each wallet's closing balance: its opening credit, plus what it received, minus what it sent.

Take four wallets and three transfers. We follow them to the end.

<figure data-figure="scheme"></figure>

The hard part is that one transfer belongs to two wallets, and some wallets are missing from one side or from both.

## Total sent and received per wallet, then combine

### Step 1: see why one big join fails

The first idea is to join `transfers` to each wallet twice: once for the rows it sent, once for the rows it received. Then one `GROUP BY` adds up both. Step through it for Amir alone.

<figure data-figure="counted-twice"></figure>

With those totals, Amir would seem to have money left, when the wallet is empty. The query raises no error. It is still right for a wallet that only sends or only receives, so the mistake is easy to miss.

### Step 2: total each side by itself

So we add up before we join. One query groups the transfers by `from_wallet` and gives the total sent. Another groups them by `to_wallet` and gives the total received.

<figure data-figure="two-totals"></figure>

Each result has at most one row for a wallet. Joining them to `wallets` can no longer repeat an amount.

We group by the wallet's id, never by `holder_name`. Two wallets can share a name, and grouping by name would merge them.

### Step 3: keep every wallet

The totals now go beside the wallets, matched on the wallet's id. A plain `JOIN` keeps only rows that match on both sides. A `LEFT JOIN` keeps every row of the table written first, here `wallets`.

<figure data-figure="which-join"></figure>

Only the left join gives a row for each wallet. It leaves a NULL, SQL's mark for a missing value, wherever a wallet has no total.

### Step 4: count a missing total as zero

Now do the sum: opening credit, plus received, minus sent. Leave the NULLs in first, then replace them.

<figure data-figure="missing-side"></figure>

`COALESCE(s.total, 0)` returns the total when there is one, and 0 when it is NULL. Both totals need it, since a wallet can lack either.

Without it the flag goes wrong too. Cleo's balance is NULL, and NULL is not below zero, so an overdrawn wallet gets a 'no'.

### Step 5: round, then flag

The statement asks for the balance rounded to two decimals, and for a flag decided on that rounded value. A `CASE` writes the flag. The only choice left is what to do at exactly zero.

<figure data-figure="below-zero"></figure>

Round before you compare. The amounts are stored as binary fractions, and many decimals have no exact binary form. A wallet that starts with 0.30 and sends 0.10 and 0.20 can end a tiny amount below zero. Rounding brings it back to zero, and its flag to 'no'.

### The whole query

`balances` works out the rounded balance once, so the flag tests the same value the query returns.

```sql
WITH sent AS (
  SELECT from_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY from_wallet
),
received AS (
  SELECT to_wallet AS wallet_id, SUM(amount) AS total
  FROM transfers
  GROUP BY to_wallet
),
balances AS (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + COALESCE(r.total, 0) - COALESCE(s.total, 0), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN sent s ON s.wallet_id = w.wallet_id
  LEFT JOIN received r ON r.wallet_id = w.wallet_id
)
SELECT holder_name,
       closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM balances
ORDER BY holder_name, closing_balance;
```

### In the interview

Say first that every wallet gets a row, so the query starts from `wallets`. Then say that sent and received are two separate totals, and why one join over both would repeat amounts.

Test it on small tables:

- a wallet with no transfers;
- a wallet that only sends, and one that only receives;
- a wallet that sends twice and receives once;
- a balance of exactly zero;
- two wallets with the same name;
- no wallets at all, which must return nothing.

The query reads `transfers` twice, once for each total, and `wallets` once. When every wallet is wanted, those full scans are the right plan. An index on `transfers(from_wallet, amount)` and one on `transfers(to_wallet, amount)` let each total be read in wallet order, without a sort. They matter most when you want only a few wallets.

A mid-level answer keeps every wallet and turns missing totals into zero. A senior answer also explains the repeated rows in step 1. It says how to avoid adding up all history on each read, for example by storing a running balance.

### Check yourself

1. In step 1, how many joined rows would Amir have with two sent rows and three received rows?
2. In step 2, why does Drew appear in neither total?
3. In step 3, why does the plain join drop Bea, who did receive money?
4. In step 4, what is Cleo's flag if the NULL stays, and why?
5. In step 5, why do we round before testing for below zero?

## One signed list of movements

Instead of two totals, write one list. Each transfer goes in twice: as a plus for its receiver and as a minus for its sender. Then a single `SUM` for each wallet covers both sides, and we add it to the opening credit.

<figure data-figure="signed-list"></figure>

`UNION ALL` puts the two halves under each other. A plain `UNION` would remove repeated rows, so two equal payments to one wallet would count once.

```sql
WITH movements AS (
  SELECT to_wallet AS wallet_id, amount AS delta FROM transfers
  UNION ALL
  SELECT from_wallet AS wallet_id, -amount AS delta FROM transfers
),
net AS (
  SELECT wallet_id, SUM(delta) AS net_total
  FROM movements
  GROUP BY wallet_id
),
balances AS (
  SELECT w.holder_name AS holder_name,
         ROUND(w.opening_credit + COALESCE(n.net_total, 0), 2) AS closing_balance
  FROM wallets w
  LEFT JOIN net n ON n.wallet_id = w.wallet_id
)
SELECT holder_name,
       closing_balance,
       CASE WHEN closing_balance < 0 THEN 'yes' ELSE 'no' END AS limit_breached
FROM balances
ORDER BY holder_name, closing_balance;
```

It also reads the transfers twice, and it groups a list twice as long. It has one join and one missing total to handle instead of two. Prefer it when there are more kinds of movement, such as fees or refunds: each is one more part of the list. Prefer the two totals when the result should also show how much was sent and received.
