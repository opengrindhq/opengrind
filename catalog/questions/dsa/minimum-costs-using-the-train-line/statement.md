There are two train routes, regular and express. A rider starts at stop 0 on the regular route. Stops are numbered 0 to n.

`regular[i]` is the fee to ride the regular route from stop `i` to stop `i + 1`. `express[i]` is the fee to ride the express route over the same stretch. Both arrays have length `n`.

`express_cost` is the fee to switch from the regular route to the express route. It is paid at the stop where the switch happens. The switch can happen at any stop, including stop 0. Switching from express back to regular is free, and riding on express costs only the ride fees.

Return an array of `n + 1` values, where the value at index `i` is the least total fee to reach stop `i`, ending on either route. The value for stop 0 is 0.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `regular` and of `express`
- `1 <= regular[i] <= 10^4` and `1 <= express[i] <= 10^4`
- `0 <= express_cost <= 10^4`
