## Pattern

Pairing rows that refer to two different people, then counting what the two have in common.

## Key insight

Two members are a match when they share at least three different tracks, and on each track both played it on the same calendar day. Count each track once per pair, and check the friendship in both orders.

## Questions that lead there

1. In the example, members 1 and 3 both played track 10 on 1 February. How many tracks do they share on matching days?
2. Members 1 and 3 both played track 11 too, but on different days. Does that track count for the pair?
3. A member plays one track three times on one day. How many shared tracks does that give, and how many should it give?
4. Before you count anything, how would you list every pair of different members who played the same track on the same day?
5. Once you have those matches, what should you count for each pair: matching rows, or the different tracks behind them? Why?
6. Where does the friendship check go, and how would you make it work whichever order a row lists the two members?
7. After you count and check friendships, which pairs remain, and how many rows does each pair give?

## Traps

- **Counting plays.** They count matching rows, so a track played many times looks like many shared tracks. Ask: 'Member 5 plays track 20 three times and member 6 plays it once. How many tracks do they share?' Run `repeat-plays-one-track`.
- **Requiring one day.** They keep the day in the count, so the three tracks must fall on a single day. Ask: 'Members 11 and 12 share one track on each of three different days. What does your query return for them?' Run `spread-across-days`.
- **Friendship in one order.** They check only the order the pair is written in. Ask: 'If the friendship row lists the larger id first, does your check still find it?' Run `reverse-friend-stored`.
- **Repeat pairs and self pairs.** They return a pair once for each qualifying day, or pair a member with themselves. Ask: 'How many rows should members 31 and 32 give when they qualify on two days, and can a member be paired with themselves?' Run `self-and-duplicate`.

## Prerequisites

- Joining a table to itself with aliases.
- Filtering groups of rows with HAVING.
- Removing duplicate rows from a result.
- Checking a pair stored in either order with OR.
