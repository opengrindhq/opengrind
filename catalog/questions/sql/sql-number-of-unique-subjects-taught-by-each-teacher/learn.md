## Pattern

Counting the different values in each group, when a value can repeat and some values are missing: group every row, and let the count skip the repeats and the NULLs.

## Key insight

A row is a listing, not a subject. The listings decide which tutors appear, so no listing is removed before the grouping. The count then looks at the subject column: it skips a NULL, and it counts each different subject once in a tutor's group. A tutor with only NULLs keeps a group with nothing to count, which is 0.

## Questions that lead there

1. Here are seven listings. Which different subjects does each of Kofi, Lena and Noor teach? (picture: by-hand)
2. Put each tutor's listings together and count the rows. Which numbers are too big, and what are the two reasons? (picture: count-rows)
3. Suppose we remove the listings with no subject before we group. Who is right now, and who is missing? (picture: where-first)
4. What should Noor show, and at which clause did we lose Noor? (picture: where-first)
5. We keep every listing this time. What could we count, other than rows, so that a NULL adds nothing? (picture: count-column)
6. Noor shows 0 now. Why is Kofi still too big? (picture: count-column)
7. Which of Kofi's rows should add to the count, and which are repeats? Does Lena's Algebra count as well? (picture: count-once)
8. Kofi works in three departments. Why is that not the number we want? (picture: departments)
9. What does the count do if we write a word in place of each NULL? (picture: placeholder)
10. Another way keeps each pair of tutor and subject once, then counts. What must the second count look at, so that Noor still shows 0? (picture: pairs-first)

## Traps

- **Counting every listing.** The query counts rows, so a repeated subject is counted each time. Ask: "Vera runs five Yoga listings. How many subjects is that?" Let them run `many-rows-one-subject`.
- **Counting departments.** One subject taught in two departments is counted twice. Ask: "Is a department the same thing as a subject?" Let them run `same-subject-two-depts`.
- **Counting the missing subject.** A NULL is replaced by a word, and the word is counted as a subject. Ask: "Bea has no subject set. Which subject did your query count?" Let them run `null-subject`.
- **Losing a tutor with no subject.** A filter removes the NULLs before the grouping, so the tutor has no rows left. Ask: "Does Bea still have a listing in the table?" Let them run `null-subject`.

## Prerequisites

- Grouping rows, and counting within each group.
- NULL: it means no value has been set, and a count of a column skips it.
- WHERE runs before GROUP BY.
- DISTINCT keeps one of each repeated value.
