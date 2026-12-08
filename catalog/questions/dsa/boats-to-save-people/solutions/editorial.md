## Scan for the best partner

Take the heaviest person still waiting. Look through the rest, from heaviest to lightest, for the first person who fits with them under the limit, and send the two together. If nobody fits, the heaviest person goes alone. Each boat costs a scan of the remaining list, and removing a person from a list is also slow, so the whole thing is O(n^2) time. It is correct, just slow for 50,000 people.

## Lightest and heaviest together

Sort the weights. The heaviest person must have a boat, so the question is only whether the lightest person can ride with them. If they fit, sending both together is never worse than making the lightest wait for a later boat. If they do not fit, the heaviest goes alone, and the lightest stays for the next round.

Keep one marker on the lightest weight and one on the heaviest. Each step counts one boat and moves the heaviest marker down. The lightest marker moves up only when the pair fits. The loop stops when the markers meet. Sorting costs O(n log n), and the scan is O(n).

Take the first example, `people = [2, 5, 3, 1]` with a limit of 6. Sorted, the weights are 1, 2, 3, 5. The markers start on 1 and 5: 1 + 5 = 6 fits, so both move, and the boat count is 1. The markers now sit on 2 and 3: 2 + 3 = 5 fits, so both move again, and the count is 2. The markers have crossed, so the answer is 2.
