You are given a list of people. Each entry `logs[i] = [birth, death]` holds the year that person was born and the year they died. Two people can have the same years.

A person is counted in every year from their birth year up to the year before their death year. They are not counted in the year they die.

<figure data-figure="question"></figure>

The population of a year is the number of people counted in it. Return the earliest year that has the largest population.

## Constraints

- `1 <= logs.length <= 100`
- `1950 <= birth < death <= 2050` for every entry.
- All values are integers.
