A laundry keeps one row for each job: who booked it, the day it was booked and the day it was handed back. We want the percentage of clients who are immediate.

<figure data-figure="meet"></figure>

The rows are jobs, but the answer is about clients. So we need one yes or no for each client, and only the first booking day may decide it.

## Earliest day per client, then all on time

### Step 1: see why any job on time is not enough

The first idea is to count every client who has a job that came back the same day.

<figure data-figure="any-on-time"></figure>

Two of these clients should not count. We have to pick out the first-day jobs before we test anything.

### Step 2: find each client's first day

We need one earliest day for each client. `GROUP BY client_id` makes the groups, and `MIN(booked_on)` takes one day from each.

<figure data-figure="first-day"></figure>

### Step 3: keep the jobs booked on that day

The groups kept only the day and lost the jobs. We join `first_day` back to the table to get them. The join has two conditions: the same client, and a `booked_on` equal to that client's first day.

<figure data-figure="keep-first"></figure>

It is tempting to skip the dates and take the lowest `job_id` as the first job. Nothing in the question says that job numbers follow the dates.

<figure data-figure="lowest-number"></figure>

### Step 4: one answer for each client

A client can still have several rows, because two jobs can share the first day. The client is immediate only if all of them were on time.

<figure data-figure="all-of-them"></figure>

`MIN` over flags of 1 and 0 means "all of them". `MAX` would mean "any of them", which is the mistake from step 1.

### Step 5: divide clients by clients

Now each client is one row with a 1 or a 0. Adding the flags counts the immediate clients, and `COUNT(*)` counts all of them.

<figure data-figure="votes"></figure>

### Step 6: check the division

The running example hides two cases. One is a percentage with a fraction. The other is a table with no jobs at all.

<figure data-figure="division"></figure>

### The whole query

Each step is one named part of the query.

```sql
WITH first_day AS (
  SELECT client_id, MIN(booked_on) AS first_booked
  FROM laundry_jobs
  GROUP BY client_id
),
first_jobs AS (
  SELECT j.client_id, j.booked_on, j.returned_on
  FROM laundry_jobs j
  JOIN first_day f ON f.client_id = j.client_id AND j.booked_on = f.first_booked
),
per_client AS (
  SELECT client_id,
         MIN(CASE WHEN returned_on = booked_on THEN 1 ELSE 0 END) AS all_same_day
  FROM first_jobs
  GROUP BY client_id
)
SELECT ROUND(100.0 * SUM(all_same_day) / COUNT(*), 2) AS immediate_percent
FROM per_client;
```

### In the interview

Say first what one row of the answer's division stands for: a client, not a job. Then ask what happens when a client books two jobs on the first day. That answer decides step 4.

Test four small tables by hand:

- a client whose first job was late and whose later job was on time;
- a client with two first-day jobs, one of them late;
- a client whose lowest `job_id` is not the earliest booking;
- a table with no jobs, which must give one row with NULL.

Neither date can be NULL here. If `returned_on` could be, the `CASE` would send that job to 0, so a job not yet returned would count as late.

The query reads the table once to find the first days, and once more to fetch those days' jobs. An index on `(client_id, booked_on)` holds each client's jobs in date order. The database can then find each first day, and the jobs on it, without sorting the table.

At mid level, get the first day and the tie right. At senior level, also say why the percentage must be taken over one row for each client, and what the index saves.

### Check yourself

1. In step 1, why does client 2 get counted, and why is that wrong?
2. In step 2, why does `MIN` on text give the earliest day?
3. In step 3, what would the join return if it matched on `client_id` alone?
4. In step 4, what would `MAX` in place of `MIN` say about client 4?
5. In step 5, what is the percentage of if you divide before grouping by client?
6. In step 6, why does an empty table give NULL and not 0?

## Per client, look for a late first-day job

"Every first-day job was on time" says the same as "no first-day job was late". So we can take each client once and search for one late job on the first day.

<figure data-figure="search"></figure>

```sql
SELECT ROUND(100.0 * SUM(CASE WHEN NOT EXISTS (
         SELECT 1
         FROM laundry_jobs j
         WHERE j.client_id = c.client_id
           AND j.booked_on = (SELECT MIN(k.booked_on) FROM laundry_jobs k WHERE k.client_id = c.client_id)
           AND j.returned_on <> j.booked_on
       ) THEN 1 ELSE 0 END) / COUNT(*), 2) AS immediate_percent
FROM (SELECT DISTINCT client_id FROM laundry_jobs) c;
```

It starts from a list of clients, so it can never count a client twice. The search also stops at the first late job it finds.

With the index on `(client_id, booked_on)`, each search reads only the first day's jobs. Over all clients, that is about the same work as the main query. It beats the main query when you want only a few clients: list just those, and no other client's jobs are read. Without the index, each search may read the whole table, and the main query is the better choice.
