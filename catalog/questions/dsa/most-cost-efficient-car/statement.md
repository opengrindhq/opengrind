Two cars are compared: a petrol car and a diesel car. Each car is given as a list of five integers, in this order:

1. the purchase price,
2. the maintenance cost per month,
3. the kilometres it runs on one litre of fuel,
4. the fuel price per litre,
5. the kilometres it is driven per month.

Over exactly 6 months, a car's total cost is its price, plus 6 months of maintenance, plus the fuel it burns. The fuel needed is the kilometres driven in 6 months, divided by kilometres per litre, times the fuel price per litre. A litre may be a fraction.

Return 0 if the petrol car has the lower total cost, 1 if the diesel car has the lower total cost, or -1 if the two totals are equal.

## Constraints
- `1 <= price <= 10^7` for each car
- `0 <= maintenance <= 10^5` for each car
- `1 <= kilometres per litre <= 100`
- `1 <= fuel price <= 500`
- `0 <= kilometres per month <= 10^5`
