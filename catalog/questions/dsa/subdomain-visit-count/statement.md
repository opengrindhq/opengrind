Each record in `cpdomains` is a visit count and a web domain, separated by one space. A domain has two or three parts separated by dots, such as `a.b.c` or `a.b`.

A visit to a domain also counts as a visit to each shorter name that ends it. So a visit to `a.b.c` also counts toward `b.c` and toward `c`.

Add up the visits for every name that appears. Return one record for each name, in the form `count name`. The records may come back in any order.

## Constraints

- `1 <= cpdomains.length <= 100`
- Each record is at most 100 characters long
- Each count is an integer from 1 to 10^4
- Each part of a domain is made of lowercase English letters
