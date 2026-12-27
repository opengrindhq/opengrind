## Pattern

One pass over the lines, reading two fields from each and collecting matches in a hash set.

## Key insight

The status is always the first word after the second quote, whatever the request holds. Counting words breaks when the request grows. A set then keeps each address once.

## Questions that lead there

1. Show `question`. Which two facts on a line does the answer depend on?
2. Where is the IP address on every line?
3. Could you reach the status by counting words? Show `count-words`, then step through it. What happened on the fifth line?
4. What always stands right before the status, however long the request is?
5. If you cut the line there, how many pieces do you get, and which one starts with the status?
6. What do all statuses from 500 to 599 have in common?
7. An address fails five times. How do you make sure it comes back once, without searching everything you kept?
8. An address fails, then gets a good response. What should happen to it? Show `collect`, then step through it.

## Traps

- **Counting only 500.** Ask: "Is a 503 a server error too?" Let them run `bad-gateway-trap`.
- **Counting words to reach the status.** Ask whether every request has the same number of words. Let them run `example-4`.
- **Looking for a 5 anywhere on the line.** Ask where else a line can hold a 5. Let them run `example-2`, where the time has one.
- **Returning an address once for each failure.** Ask what a repeated line does to the result. Let them run `repeat-same-ip`.
- **Keeping only the last status of each address.** Ask whether a later good response undoes a failure. Let them run `example-4`.
- **Searching a list before each addition.** Ask how long the list can get. Let them run `all-errors-log`, which is too slow that way.

## Prerequisites

- Splitting a string at a character.
- Adding to a set, and what it does with a value it already holds.
