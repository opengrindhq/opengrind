Each employee has a name and a salary. `names[i]` is the name of the employee whose salary is `salaries[i]`.

Return the name of the employee who earns the second-highest salary.

<figure data-figure="question"></figure>

- The second-highest salary is the highest one below the top salary. Employees who share the top salary are not second.
- If several employees earn the second-highest salary, return the name that comes first in the input.
- If there is no second-highest salary, return an empty string.

## Constraints

- `1 <= names.length == salaries.length <= 10^5`
- Each name is 1 to 20 letters or digits, and all names are different.
- `0 <= salaries[i] <= 10^9`
