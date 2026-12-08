## Pattern

Grouping text values where one value can be written in more than one way.

## Key insight

Two spellings of one domain count as one only after you make them the same. Tidy the text first, then filter and count. Filtering or grouping on the raw text gives wrong counts.

## Questions that lead there

1. In the example, which members share a domain, and what do their addresses look like?
2. Is there an address in the example that does not end in .com? Which member uses it, and should that member be counted?
3. Suppose one member typed their domain in capitals. Would your query still put them with everyone else at the same domain?
4. Does your query treat a subdomain and its parent as one domain? Should it?
5. Which member has no address on file, and what does your query do with that row before counting?
6. Once every domain is written the same way, how would you keep only the ones that end in .com and count each one?
7. In what order should the rows come back, and can a domain appear twice?

## Traps

- **Grouping the raw text.** They group the domain as typed, so one domain splits in two. Ask: Are two spellings that differ only in capitals the same domain? Run `uppercase-domain`.
- **Testing the ending before tidying.** They check the ending on the capitals as typed, so a domain typed in capitals is dropped. Ask: Does a domain typed in capitals still end in .com for your test? Run `uppercase-domain`.
- **Lookalike endings.** They match any domain that contains com. Ask: Does a domain with com in the middle but ending in .org count? Run `org-domain`.
- **Merging subdomains.** They cut each domain down to its last two parts. Ask: Is a subdomain the same domain as its parent? Run `subdomain-domain`.

## Prerequisites

- Reading part of a text column.
- Grouping rows and counting each group.
- Letter case can make two values look different.
- Filtering rows with a test on text.
