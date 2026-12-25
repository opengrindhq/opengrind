Each string in `cpdomains` is one record: a visit count, a space, and a web domain, such as `"5 mail.shop.com"`. A domain has two or three parts with a dot between them.

A visit to a domain also counts as a visit to each shorter name that ends it. So a visit to `mail.shop.com` also counts toward `shop.com` and `com`.

<figure data-figure="question"></figure>

Add up the visits for every name, across all the records. The same domain may appear in more than one record.

Return one string for each different name, in the form `"count name"`, where `count` is its total. The strings may come in any order.

## Constraints

- `1 <= cpdomains.length <= 100`
- Each record is at most 100 characters long.
- Each visit count is an integer from 1 to 10,000.
- Each part of a domain is one or more lowercase English letters.
