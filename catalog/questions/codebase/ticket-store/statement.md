You've just joined the team behind a small ticket shop. Organisers add events, buyers search for them, put seats in a cart and check out, sometimes with a discount code. Support has a list of open issues, and product wants buyers to be able to hold seats while they decide.

The tests call the `TicketStore` class in `{{path:store}}`:

- `TicketStore()` makes an empty shop.
- `{{sig:add_event}}` adds an event. `when` is a time such as `"2027-3-9 19:30"`: year, month and day, then hours and minutes on a 24-hour clock. Months, days and hours may have a leading zero or not; minutes always have two digits. Seats are numbered from 1 to `seats`, and every seat costs `price` cents. A time that can't be read, fewer than 1 seat or a negative price adds nothing, and an id already added is left as it was.
- `{{sig:search}}` returns the ids of the events from day `start` to day `end`, both days included, with days written like `"2027-3-1"`. The events come earliest first, and events at the same minute come in the order they were added. Pages count from 1 and hold `size` events each. A page past the end, a page or size below 1, a start after the end, or a day that can't be read gives an empty list.
- `{{sig:add_code}}` adds a discount code, or changes the percent of one already added. A blank code, or a percent outside 1 to 100, is ignored. Codes match exactly, capitals included.
- `{{sig:add_to_cart}}` puts a seat in the buyer's cart and returns true. It returns false if there is no such event or seat, the seat is sold, it is in this buyer's cart already, or the cart already holds 10 seats. A cart keeps nothing from anyone else: two buyers may have the same seat in their carts, and the first to check out gets it.
- `{{sig:remove_from_cart}}` takes a seat out of the cart, or returns false if it wasn't there.
- `{{sig:checkout}}` buys every seat in the cart, or none. The buyer pays the total of the seats' prices less the code's discount, which is the code's percent of that total, rounded down to a whole cent. A code of `""` or one the shop doesn't have takes nothing off. It returns the cents paid, or -1 when the cart is empty or one of its seats has been sold since it was added. The cart is empty afterwards either way. Orders are numbered 1, 2, 3 in the order checkouts succeed.
- `{{sig:cancel}}` cancels an order and puts its seats back on sale. It returns the cents that were paid, or -1 for an order that doesn't exist or is already cancelled.
- `{{sig:orders}}` returns the numbers of the buyer's orders that aren't cancelled, oldest first.
- `{{sig:seats_left}}` returns how many of the event's seats are for sale, or 0 for an event the shop doesn't have.

Run the tests to see where things stand. When you submit, hidden tests check the same rules on more cases, some of them on a busy shop: hundreds of events, venues of tens of thousands of seats, thousands of buyers and tens of thousands of calls. Each of those has a few seconds at most.
