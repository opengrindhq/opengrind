You have `buckets` buckets of liquid, where exactly one bucket contains poison and the rest contain fresh water.

To identify the poisoned bucket, you can feed samples to test pigs:
- In each round of testing, you choose which live pigs drink from which buckets. A pig may taste any selection of buckets simultaneously. A bucket can be tasted by multiple pigs.
- Tasting takes no time. Once pigs drink, you must wait `minutes_to_die` minutes to observe the results.
- Any pig that tasted the poisoned bucket dies after `minutes_to_die` minutes. Surviving pigs can participate in subsequent rounds.
- You have at most `minutes_to_test` minutes in total.

Testing is sequential: you feed, wait exactly `minutes_to_die` minutes, see which pigs died, and only then feed again. Pigs that died cannot be used again.

Return the minimum number of pigs required to guarantee finding the poisoned bucket within the allotted time. If only one bucket exists, it is already known to be the poisoned one, so the answer is `0`.

## Constraints

- `1 <= buckets <= 1000`
- `1 <= minutes_to_die <= minutes_to_test <= 100`
