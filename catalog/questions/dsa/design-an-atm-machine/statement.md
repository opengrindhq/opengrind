A cash machine holds banknotes of five values, in dollars: 20, 50, 100, 200 and 500. It starts empty.

Implement the class `ATM`:

- `ATM()` creates an empty machine.
- `deposit(banknotes_count)` adds notes to the machine. `banknotes_count` lists five counts, the notes to add of the values 20, 50, 100, 200 and 500, in that order.
- `withdraw(amount)` pays out `amount` dollars. It returns five counts, the notes handed out of each value in the same order.

Withdrawals take the largest notes first. For each value in turn, from 500 down to 20, the machine hands out as many notes of that value as it holds and as the amount still owed allows. It never skips a value to use a smaller one. If the amount is not paid in full after the 20 notes, the withdrawal fails: `withdraw` returns `[-1]` and the machine keeps all of its notes.

## Constraints

- `banknotes_count.length == 5`
- `0 <= banknotes_count[i] <= 10^9`
- `1 <= amount <= 10^9`
- At most 5000 calls to `deposit` and `withdraw` in total, and at least one call to each of them
- The counts in all deposits add up to at most 10^9
