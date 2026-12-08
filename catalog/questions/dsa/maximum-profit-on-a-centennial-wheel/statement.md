A wheel carries riders in gondolas. Each gondola holds up to four riders. Every turn of the wheel costs `running_cost` dollars, whether or not anyone rides on that turn.

Before turn `i` (counting from 0), `customers[i]` new people reach the wheel and join the back of the line. On each turn, up to four people at the front of the line board, and each one who boards pays `boarding_cost` dollars. Anyone who does not fit waits in line for a later turn.

You may stop after any turn. Your profit at that point is the money from boarding so far minus the running cost of every turn so far. The wheel can keep turning after the last arrival, and the line keeps moving with no new people, so those turns count too.

Return the smallest number of turns at which the profit reaches its highest value. Only a profit above zero counts. If no turn gives a profit above zero, return `-1`.

## Constraints

- `n == customers.length`
- `1 <= n <= 10^5`
- `0 <= customers[i] <= 50`
- `1 <= boarding_cost, running_cost <= 100`
