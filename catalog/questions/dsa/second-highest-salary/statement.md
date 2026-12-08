Each employee has a name and a salary. Names are unique.

Find the name of the employee who earns the second-highest salary.

Salaries can tie. The second-highest salary is the second-largest distinct value: if two or more employees share the top salary, they do not count as second, and the next lower salary does. If several employees earn the second-highest salary, return the name that comes first in the input. If there is no second-highest salary, return an empty string.

`names[i]` is the name of the employee whose salary is `salaries[i]`.

## Constraints

- `1 <= names.length == salaries.length <= 10^5`
- Each name is 1 to 20 letters or digits, and all names are different.
- `0 <= salaries[i] <= 1000000000`
