You start with `num_bottles` full water bottles and an exchange price of `num_exchange`. You may do these two things, in any order and as often as you like:

- Drink full bottles. Each bottle you drink becomes an empty bottle.
- Trade `num_exchange` empty bottles for one full bottle. Right after a trade the price goes up by one, so the next trade needs one more empty bottle than this one did. The full bottle you get can be drunk, and once drunk it is an empty bottle again.

At any one price you can make only one trade. For example, with a price of 1 you cannot make three separate trades of one empty bottle each.

Return the most bottles you can drink.

## Constraints

- `1 <= num_bottles <= 100`
- `1 <= num_exchange <= 100`
