You've just joined the team that keeps a warehouse's stock ledger. Deliveries come in as lots, shipments go out from the oldest stock first, customers send things back, and now and then someone counts the shelves. The ledger answers what is on hand, what it is worth and what the goods shipped cost. The warehouse has a list of open issues, and the clerks want a way to take back a move they recorded by mistake.

The tests call the `InventoryLedger` class in `{{path:ledger}}`.

**Days and money**

- Days are written `YYYY-MM-DD`, such as `2027-03-09`. A move on a day that isn't a real day written that way is refused.
- Moves come in day order. A move dated before the latest move recorded is refused; any number of moves may share a day. A refused move changes nothing.
- A unit cost is in dollars, written as one to nine digits, then a point and one to three more digits if there is a fraction, such as `"2.495"`, `"0.5"` or `"12"`, with no sign and no spaces. Every amount the ledger returns is in whole cents.
- **The rounding rule.** When one line of a move takes units from one lot, those units cost their number times the lot's unit cost, rounded to the nearest cent, with half a cent rounding up. Units that one return brings back from one lot cost the same way, as one amount. A move's cost is the sum of those amounts. A lot's value is its units left times its unit cost, rounded the same way, and an item's value is the sum over its lots.

**The calls**

- `InventoryLedger()` makes an empty ledger.
- `{{sig:receive}}` records a delivery: a new lot of `quantity` units at `{{id:unit_cost}}` each, at the back of the item's line. It returns false, and records nothing, for a quantity below 1, a cost written any other way, or a day refused as above.
- `{{sig:ship}}` ships `quantities[i]` units of `items[i]` for every `i`, all or nothing. Each line takes from the item's oldest lot first, and a later line of the same shipment takes what the earlier lines left. It returns the shipment's cost, or -1 when it ships nothing: the lists are empty or differ in length, a quantity is below 1, the day is refused, or the ledger doesn't hold enough of an item for the whole shipment. Shipments are numbered 1, 2, 3 in the order they succeed; a refused one takes no number.
- `{{sig:return_units}}` records `quantity` units of `item` coming back from the shipment with that number. The units come back at the cost they left at: the units the shipment took last come back first. What comes back from one lot goes to the back of the item's line as one new lot, even when two lines of the shipment took from that lot, and the lot taken from last is added back first. It returns the cost of the units returned, or -1 for no such shipment, an item the shipment didn't carry, a quantity below 1, more units than the shipment carried of that item less what has already come back from it, or a refused day.
- `{{sig:count}}` records a stock count that found `counted` units on the shelf. If that is fewer than the ledger holds, the difference is written off, oldest lot first. If it is more, the difference joins the back of the line as one lot at the unit cost of the item's latest receipt (returns and counts aren't receipts), or at 0 if the item was never received. It returns false, and records nothing, for a count below 0 or a refused day.
- `{{sig:on_hand}}` returns how many units the ledger holds, and `{{sig:value}}` what they are worth. Both are 0 for an item the ledger has never seen.
- `{{sig:cost_of_goods}}` returns the cost of the item's units shipped from day `start` to day `end`, both days included, less the cost of its units returned on those days. A return counts on the day it comes back, not the day it was shipped. Units written off by a count aren't goods shipped. A start after the end, or a day that can't be read, gives 0.

Run the tests to see where things stand. When you submit, hidden tests check the same rules on more cases, and some replay a busy year: up to 160,000 moves and 80,000 lots of one item, and up to 60,000 questions about value or cost of goods in one test. Each of those has a few seconds at most.
