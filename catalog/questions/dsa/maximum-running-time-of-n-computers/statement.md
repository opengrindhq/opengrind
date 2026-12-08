You have n computers and a set of batteries. Battery i holds `batteries[i]` minutes of charge, and it can run one computer for that long. Batteries cannot be recharged.

At the start, load each computer with no more than one battery. From then on, at any whole minute, you may take a battery out of a computer and put in another one, as many times as you like. A battery can be new, or one taken from another computer. Removing and inserting take no time.

Return the longest number of whole minutes during which all n computers can run at the same time. The answer can be bigger than a 32-bit integer can hold.

## Constraints

- `1 <= n <= batteries.length <= 10^5`
- `1 <= batteries[i] <= 10^9`
