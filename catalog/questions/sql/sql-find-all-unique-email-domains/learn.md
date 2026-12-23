## Pattern

Count rows by a piece of text cut from a longer one, when the same value can be typed in more than one way.

## Key insight

The database groups text that is exactly the same. So give each domain one spelling first: cut out the text after the at-sign and make it lower case. Every later step, the test for `.com`, the grouping and the sort, then reads that one spelling.

## Questions that lead there

1. Six members have these addresses. Which domains should be in the answer, and who uses each one? (picture: members)
2. How could you find where the domain starts in Ada's address? What happens to Tom, who has no address? (picture: cut)
3. Ada, Mia and Zoe use one domain. If you group by the text as typed, how many rows do they give, and why? (picture: spellings)
4. What could you do to the text so that all three fall into one group? (picture: spellings)
5. Raj's domain has .com in the middle. How do you ask for .com at the very end? (picture: ending)
6. Suppose the test for .com runs on the typed text and tells capitals from small letters. Whose row is lost? (picture: too-early)
7. Four rows are left. What does each clause do to turn them into the answer? (picture: counted)
8. Someone keeps only the last two parts of each domain. What happens to Leo? (picture: shorten)

## Traps

- **Grouping the typed text.** The candidate groups by the domain as it was typed, so one domain comes back in several rows. Ask: "Two members typed the same domain with different capitals. How many rows should they give?" Let them run `uppercase-domain`.
- **Testing the ending too early.** The candidate tests the typed text with a test that tells capitals from small letters, so an ending in capitals is lost. Ask: "Mo typed the whole domain in capitals. Does your test keep that row?" Let them run `uppercase-domain`.
- **Looking for .com anywhere.** The candidate puts a wildcard after .com as well, so a domain that ends in .com.au passes. Ask: "What are the last letters of Raj's domain?" Let them run `one-of-each`.
- **Merging subdomains.** The candidate keeps only the last two parts of each domain. Ask: "Dee and Eli have different domains. Does your result still show both?" Let them run `subdomain-domain`.

## Prerequisites

- Finding a character in a text, and copying the text after it.
- Testing text against a pattern with `LIKE`, where `%` stands for any text.
- Grouping rows and counting each group.
- NULL: a function of NULL is NULL, and a test on it is never true.
