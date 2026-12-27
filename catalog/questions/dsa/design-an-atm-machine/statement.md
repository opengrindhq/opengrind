A cash machine holds banknotes of five values, in dollars: 20, 50, 100, 200 and 500. It starts empty.

Build a class `ATM` with these members:

- `ATM()` makes an empty machine.
- `deposit(banknotes_count)` adds notes to the machine. `banknotes_count` lists five counts: how many notes of 20, 50, 100, 200 and 500 go in, in that order.
- `withdraw(amount)` asks for `amount` dollars. If the machine can pay, it returns five counts in the same order: how many notes of each value come out. Those notes leave the machine.

A withdrawal follows a fixed rule. It goes through the values from 500 down to 20. For each value, it uses as many notes as it can: no more than the machine holds, and no more than the amount still owed allows. It never uses fewer notes of a value to make the rest work out.

If some of the amount is still owed after the 20 notes, the withdrawal is refused. `withdraw` then returns `[-1]`, and the machine keeps all of its notes. This holds even if some other choice of notes would have paid the amount.

The picture shows the calls of the first example, in order. For each withdrawal, work out how many notes of each value come out, or whether it is refused.

<figure data-figure="question"></figure>

## Constraints

- `banknotes_count.length == 5`
- `0 <= banknotes_count[i] <= 10^9`
- `1 <= amount <= 10^9`
- At most 5000 calls are made to `deposit` and `withdraw` in total, with at least one call to each.
- The counts in all deposits add up to at most 10^9.
