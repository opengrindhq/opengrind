## Pattern

One pass over the list that keeps the highest salary so far and the highest salary below it.

## Key insight

Once two different higher salaries have been read, an employee can never be second. So two places are enough. When someone beats the top salary, the old top is the highest salary below it, so it moves down to second place. A tie with either place changes nothing, so each place keeps the first name that earned its salary.

## Questions that lead there

1. Show `question`. Who earns the top salary? Who is the answer, and why isn't it Dee?
2. If the employees were in order, highest salary first, where would you look? Show `skip-one` up to the red employee. What went wrong there?
3. Whom must we pass before we take an employee? Show the rest of `skip-one`.
4. Sorting puts every salary in order. How many of those salaries does the answer depend on?
5. You have read two different higher salaries. Can an employee below both still be the answer?
6. So what do you need to remember while you read the list once? Show `hold-two` at the start.
7. Ben beats the top salary. Where does Ana go, and why is nobody better for that place? Step `hold-two` to Ben.
8. Cy earns less than Ben. When does Cy take second place? Step on to Cy.
9. Dee ties with Ben. What should change? Step `hold-two` to the end.
10. What happens to second place while everyone ties? Show `ties-at-the-top`, then step through it.
11. Two employees tie for second place. Whose name stays, and what in the code keeps it?

## Traps

- **Skipping only one employee after a sort.** Ask who comes second in the sorted list when three employees share the top salary. Let them run `top-tie-trap`.
- **Replacing the name on a tie.** Ask which of two tied employees the statement wants. Let them run `second-tie-earliest`.
- **Losing the old top.** Ask where the old top goes when someone beats it. Let them run `rising`.
- **Naming someone when everyone ties.** Ask whether a second-highest salary exists then. Let them run `all-equal`.
- **Starting the places at zero.** Ask how the code would tell an empty place from an employee who earns zero. Let them run `zero-tie`.

## Prerequisites

- Reading two lists side by side in one loop.
- Comparing two values, and updating a variable as you go.
