## Compare every pair

An element shares a property only if some other element matches it. We don't know which other element that is.

The simplest way is to try them all. Take every pair of elements and compare their first values, then their second, then their third. If any of the three match, mark both elements as found.

The picture below runs this on the fourth example. The grid on the right has one cell for each pair. Watch elements 30 and 20: both hold a 4, but in different properties, so the pair is crossed out.

<figure data-figure="every-pair"></figure>

Marking both elements matters. Marking only the later one of each pair would lose 30, whose only match comes after it.

This is correct, because no pair is skipped. But 100,000 elements make about 5 billion pairs. That is O(n²) time, which is too slow. The marks take O(n) space.

## Count the values of each property

We never needed to know who an element matches, only whether anyone does. A count answers that.

Take one property. If 4 is held by two elements there, each of them has a partner. If 2 is held by one element, that element has no partner for it.

So go through the elements once and count how many hold each value. Keep a separate hash map of counts for each property. A hash map finds the count of a value in one step, on average.

<figure data-figure="counting"></figure>

The picture shows two cases that must not match:

- **A value repeated inside one element.** Element 10 holds 5 twice. The two 5s go to different counts, so both stay at 1.
- **The same value in another property.** Element 20 holds 4 in third. The count of 4 in first does not change.

Now go through the elements a second time and ask the counts. The element itself is always one of those counted, so a count of 1 means nobody else. A count above 1 means another element holds that value too.

<figure data-figure="reporting"></figure>

The ids come out in input order: 30, 40, 20. The question asks for ascending order, so sort them at the end.

### Why it is correct

Each element adds exactly one to one count in each property. So a count in a property is the number of different elements holding that value there. It is above 1 exactly when two elements share the value.

The near miss is one set of counts for all three properties. On `[1, 5, 6, 7]` and `[2, 8, 5, 9]` it counts 5 twice and reports both elements. The 5s sit in different properties, so the right answer is an empty list.

The second pass matters too. While the first pass is still running, element 30 has a count of 1 for its 4. Its partner, 40, has not arrived yet. Only finished counts can be trusted.

### Cost

The two passes do three lookups per element, so they take O(n) time on average. Sorting the ids takes O(n log n), and that is the total. The C++ version uses an ordered `map`, whose lookups take O(log n), so its total is the same.

The counts hold at most one entry per value, 3n in all. That is O(n) space.
