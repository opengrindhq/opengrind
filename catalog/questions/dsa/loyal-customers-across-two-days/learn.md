## Pattern

Grouping: read each entry once and collect it under its key, then decide each key from its own group.

## Key insight

A customer is settled by two facts, which days they came and which different pages they viewed. One set of pages per customer per day holds both, so the logs are read only once.

## Questions that lead there

1. Show `question`. Which customers are in both logs? Which of those viewed two different pages?
2. Can you decide on a customer from a single entry? Why not?
3. How would you check just one customer, with no cleverness? Show `reread`, then step through it.
4. What are all the crosses in that picture? How many reads is that for 100,000 customers and 200,000 entries?
5. Each entry belongs to one customer. If you read it only once, where should its page go?
6. What happens when the same page comes again? So what should each customer's row be: a list, a count or a set? Show `views`, then step through it.
7. Why keep the two days apart? Show `group`, then step through the seven views.
8. Now settle each customer from their row. What do you check first, and what do you do with the two sets? Step through the last three.
9. Why is it fine that customer 7 is never checked?

## Traps

- **Counting views.** Three views of one page are still one page. Let them run `repeat-views-trap`.
- **Adding the two days' page counts.** A page viewed on both days is counted twice. Ask what the joined set holds, and let them run `one-page-each-day`.
- **Checking each day alone.** The two pages may come on different days. Let them run `several-winners`.
- **Forgetting the second log.** Five pages on day one are not enough without day two. Let them run `second-log-empty`.

## Prerequisites

- A hash map: storing a value under a key and finding it again in constant time on average.
- A set: each value is kept once, and two sets can be joined.
