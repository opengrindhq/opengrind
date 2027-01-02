## Reread both logs for each customer

One customer's views can be anywhere in either log. So we can't judge a customer from a single entry.

The simplest way is to judge one customer at a time. Take a customer from the first log and read both logs from start to end. Collect that customer's different pages, and note whether day two names them. Keep the customer if it does and there are at least two pages.

Customers who are only in the second log can't be in the answer, so we never check them.

The picture below does this on the first example. Each row is one customer, and each column is one entry. Watch how many cells are crosses: entries read for somebody else.

<figure data-figure="reread"></figure>

It is correct, because every entry is read for every customer who could count. But with 100,000 customers and 200,000 entries, that is 20 billion reads. This is O(n²) time, where `n` is the number of entries in both logs. The space is O(n), for the list of different customers and the pages of one of them.

## Group pages by customer, then check both days

Every row of that picture read the same entries again. Each entry belongs to only one customer. So we can read it once, and put its page where that customer's other pages are.

Keep a set of pages for each customer, one for each day. A set holds each value once, so a repeated view changes nothing. Keeping the days apart also shows who came on both.

Then go through the customers of day one:

1. If day two has no set for this customer, skip them.
2. Otherwise join the two sets. Keep the customer if at least two pages are left.

The picture below runs this on the first example. First watch each view land in its customer's row. Then watch each customer settled from that row, with no more reading of the logs.

<figure data-figure="group"></figure>

Finding a customer's set is one lookup in a hash map. Collecting entries under a shared key like this is called grouping.

### Why it is correct

The answer needs two facts about a customer: which days they came, and how many different pages they viewed. Each row holds both. A customer of day one with no set for day two fails the first. A customer only in day two isn't in day one's rows, so they are never added. Each customer has one row, so nobody is listed twice.

### Where it goes wrong

A tempting shortcut keeps a count of views instead of the pages. The picture below runs it on a customer who views one page three times.

<figure data-figure="views"></figure>

Two more mistakes look close to right:

- **Adding the two sets' sizes.** In `one-page-each-day`, the customer views page 3 on both days. One plus one is two, but it is one page. Join the sets first, then count.
- **Checking each day alone.** In `several-winners`, every customer views one page a day, and the two pages differ. No single day has two pages, yet all three customers count.

### Cost

Each entry is read once and stored once. Joining the sets handles each stored page at most once more. Each lookup and insert is constant time on average, so this is O(n) time. The sets hold at most one page for each entry, so the space is O(n).
