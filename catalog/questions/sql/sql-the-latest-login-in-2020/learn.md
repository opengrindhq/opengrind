## Pattern

The latest event for each person inside one period: keep only the rows in the period, then take one maximum for each group. The period is a range over full times, not dates.

## Key insight

The rows must be cut down before the latest is picked, or a login from another year wins. The times are text that sorts in time order, so a year is a stretch of that order. It starts at the first moment of 2020 and stops just before the first day of 2021. A date with no clock sorts before every login of that day, so it works as a start and fails as a last day.

## Questions that lead there

1. Here are five logins by three patrons. What should the answer be for each patron, and which patron gets no row? (picture: logins)
2. How do we get one row for each patron with the latest time in it? (picture: latest-ever)
3. Two of those rows are wrong. What do they have in common, and should we fix it before or after the groups are made? (picture: latest-ever)
4. The times are text. When we sort them as text, why do they also come out in time order? (picture: start-line)
5. Put the text '2020-01-01' into that order. Which login falls before it, and why does the login at that same midnight fall after it? (picture: start-line)
6. Now the other edge. If the end is the text '2020-12-31', where does the login at 15:20 that day fall, and what does patron 1's answer become? (picture: end-line)
7. Which end keeps every moment of 31 December and still drops the next midnight? (picture: end-line)
8. With only the right logins left, what does each patron's row show, and why is patron 3 missing? (picture: latest-in-year)
9. Suppose we read the year out of each time instead. Which logins stay, and what would that cost on a big table? (picture: year-read)

## Traps

- **Ending at the last date.** The range stops at the date 31 December, so every login later that day is lost. Ask: "Does a login at 15:20 on 31 December come before or after the text '2020-12-31'?" Let them run `year-end-edge`.
- **Ending too late.** The range runs to the end of 1 January 2021, so logins of that day count. Ask: "Which year is midnight on 1 January 2021 in?" Let them run `both-edges`.
- **No end at all.** The query keeps everything from 1 January 2020 on. Ask: "What happens to a patron who came back in 2021?" Let them run `outside-only-user`.
- **No start at all.** The query keeps everything before 2021. Ask: "What does your query return for a patron who only logged in during 2019?" Let them run `year-start-edge`.

## Prerequisites

- Keeping rows with `WHERE`, and joining two tests with `AND`.
- Grouping rows by a column and taking a maximum for each group.
- Comparing text: from the left, one character at a time, with the shorter text first when one begins with the other.
