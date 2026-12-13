## The question {#question}

A site wants to show how often each page was viewed today.

{{figure: question}}

## What we're building {#scope}

A count per page, a minute behind at most.

## The numbers that matter {#numbers}

At peak, {{peak_views}} arrive.

## Step 1: Count every view {#one-table}

Start with one table.

> Think first: What's the simplest way to count views?

Each page has a **counter row**, a row that holds one running count.

```sql
UPDATE counts SET views = views + 1 WHERE page = 'home';
```

## Step 2: Add up views in memory {#batch}

> Think first: How do we write less often?

We get {{peak_views}}, and one database takes {{db_writes}}, as {{fig:write-load}} shows.

{{figure: write-load}}

So each server adds up its views for a second. That's **batching**.

## Step 3: Serve the page from a cache {#read-cache}

> Think first: Does every load need the database?

The page reads a cache instead.

{{figure: map@read-cache}}

## The final design {#final}

{{figure: flow-view}}

| Part | Holds |
|---|---|
| Count store | a row per page |
| Count cache | today's totals |

## In the interview {#interview}

Spend most of the time on the writes.

{{levels}}

## Recap {#recap}

{{check-yourself}}

## Go deeper {#go-deeper}

### A server restarts {#restart}

A server that restarts loses at most one second of views.
