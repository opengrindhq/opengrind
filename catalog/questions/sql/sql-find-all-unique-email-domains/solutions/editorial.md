A choir has its members' email addresses. We want each domain that ends in `.com`, with the number of members who have an address there. Here are six members, and the answer worked out by hand.

<figure data-figure="members"></figure>

The hard part is deciding when two addresses use the same domain. Capitals don't make a new domain, but an extra part in front does. The database compares plain text, so it already keeps the longer domain apart. The capitals are the part our query has to deal with.

## Lower-case the domain, then count

### Cut out the domain

The table stores whole addresses, so first we need the text after the `@`. SQLite has two functions for this. `instr` finds where a piece of text starts, and `substr` copies the text from a given place.

<figure data-figure="cut"></figure>

In the query this is `substr(contact_email, instr(contact_email, '@') + 1)`. The `+ 1` steps past the `@` itself.

### Make every domain lower case

We could group by this text straight away. Watch what happens to the domain that three members share.

<figure data-figure="spellings"></figure>

So `lower()` goes around the cut, before anything reads the result. We do both in a `WITH`, a named query that comes first, and call the new column `domain`. Every later clause then sees one spelling.

### Keep the domains that end in .com

`LIKE` compares text with a pattern. Where we put the `%` decides which part of the text we test.

<figure data-figure="ending"></figure>

The dot in the pattern matters too. Without it, `'%com'` would accept any domain whose last letters are `com`, even with no dot before them.

### Test after lower(), not before

The order of these two steps matters. A test on the typed text can lose a domain that belongs in the answer.

<figure data-figure="too-early"></figure>

SQLite's `LIKE` ignores the case of English letters, so here it would have let that row through. In some other databases `LIKE` tells capitals from small letters, as `GLOB` does. Testing the lower-case text gives the right rows in both.

### Count each domain

Now each row holds one tidy domain, and the counting is short.

<figure data-figure="counted"></figure>

`COUNT(*)` counts members. If two members share one address, both count.

### Leave subdomains whole

One more idea looks helpful and is wrong here. It treats a subdomain as if it were its parent, the domain without the extra part.

<figure data-figure="shorten"></figure>

Here is the whole query.

```sql
WITH tidy AS (
  SELECT lower(substr(contact_email, instr(contact_email, '@') + 1)) AS domain
  FROM choir_members
  WHERE contact_email IS NOT NULL
)
SELECT domain, COUNT(*) AS address_count
FROM tidy
WHERE domain LIKE '%.com'
GROUP BY domain
ORDER BY domain;
```

The `IS NOT NULL` test makes the intent clear, but the answer doesn't depend on it. The domain of a NULL address is NULL, and `NULL LIKE '%.com'` is not true, so the second `WHERE` would drop that row too.

### In the interview

Say first what makes two domains the same: capitals don't matter, and a subdomain is separate. Ask about both if the question doesn't say.

Test it on small tables:

- one domain typed with different capitals, including an ending in capitals
- a domain that ends in `.com.au`, and one that ends in `.org` but has `com` in its name
- a subdomain and its parent
- a member with no address
- a table where nothing ends in `.com`, which gives no rows

Each domain comes back once, so the order has no ties. A group exists only when a row falls into it, so no count is 0.

The query reads every member once, then groups the rows that are left. An index, a sorted copy of a column, on `contact_email` doesn't help. It is sorted by the start of the address, and the domain is at the end.

A mid-level answer gets one spelling before it filters and groups. A senior answer also says that `LIKE` treats capitals differently from one database to another. For a large table read often, it stores the lower-case domain in its own column with an index, so the rows can be read already in groups.

### Check yourself

- Why does the cut start one place after the `@`?
- What does `GROUP BY` do with three spellings of one domain, and why?
- What does the second `%` in `'%.com%'` let in?
- Whose row is lost when a case-sensitive test runs before `lower()`?
- Why is the subdomain's row missing when we keep only the last two parts?
