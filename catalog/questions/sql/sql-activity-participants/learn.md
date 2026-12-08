## Pattern

Grouping rows to count them per group, then comparing each count with the highest and lowest counts from the same set of groups.

## Key insight

The two ends come only from circles that have at least one reader, and a circle counts only when its count is strictly between them. A circle with no readers is not counted at all, and a tie with either end leaves a circle out.

## Questions that lead there

1. In the example, how many readers does Crime Club have, and how many does Sci-Fi Lab have? Which of the two sets the top count and which sets the bottom?
2. Suppose a circle in the library list has no rows in circle_joins. Does it show up in circle_joins at all? Should it be given a count of zero?
3. Look at Poetry Tuesday and Graphic Novels in the example. Why do they come back, while Crime Club and Sci-Fi Lab do not?
4. Suppose two circles both have the highest count. Is either one still the top, and should either come back?
5. Where would you read the highest and the lowest count from? Which circles should be in that set?
6. Once you have both numbers, how would you test each circle's count against them in one filter?
7. What should the answer be when every counted circle has the same count, or when only two circles have readers?

## Traps

- **Empty circles as zero.** They use a left join, so a circle with no readers gets a count of zero and sets the lowest count. Ask: "What count does Quiet Corner get, and should that count be the lowest?" Run `zero-circle-minimum`.
- **One circle dropped per end.** They drop a single circle at the top and a single one at the bottom. Ask: "If two circles share the highest count, how many does your query drop at the top?" Run `tied-maximum`.
- **Ties at the bottom.** They make the same slip at the low end. Ask: "Kite Club and Lark Club both have two readers. Should either one come back?" Run `tied-minimum`.
- **Positions instead of counts.** They number circles from each end and drop the first in each order. Ask: "When every count is the same, which circle comes first in the order?" Run `all-equal`.

## Prerequisites

- Grouping rows with `GROUP BY` and counting each group.
- Joining two tables, and knowing what an outer join keeps that an inner join drops.
- Scalar subqueries that return one value, such as `MIN` and `MAX`.
- Comparing numbers with strict greater-than and less-than tests.
