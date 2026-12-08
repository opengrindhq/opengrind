## Count each year

Go through every year from 1950 to 2050. For each one, count the people whose birth year is at or before it and whose death year is after it. Keep the year with the highest count, and keep the earlier year when two tie.

There are only 101 years and at most 100 people, so this takes about ten thousand checks. That is fast enough for these limits, so it is a fine answer here. Its time is O(Y * n), where Y is 101 and n is the number of people.

## Running total of changes

The population only changes at a birth or a death. Add 1 at each birth year. Take 1 away at each death year, since that person is no longer counted from then on.

Walk the years in order, keeping a running total of those changes. The total at each year is that year's population. Keep the earliest year where the total is highest.

Take `[[1955, 1958], [1957, 1963], [1961, 1964]]`. The change at 1955 is +1, at 1957 is +1, at 1958 is -1, at 1961 is +1, at 1963 is -1 and at 1964 is -1. The running total is 1 in 1955 and 1956, 2 in 1957, 1 in 1958, 1 in 1959 and 1960, 2 in 1961 and 1962, and 1 in 1963. The first year with the peak of 2 is 1957.

Making the changes takes one pass over the people, and the walk over the years takes one more pass. The time is O(n + Y), and the space is O(Y) for the change array.
