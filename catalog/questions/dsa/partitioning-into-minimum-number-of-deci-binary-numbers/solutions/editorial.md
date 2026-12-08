## Peel off one number at a time

Each deci-binary number has a one or a zero in every place. So one number can be taken away by subtracting one from every place that still holds a non-zero digit. Repeat until every digit is zero. Each round removes one number.

A place holding digit d is non-zero for exactly d rounds, so the number of rounds is the largest digit. The method is correct, but it walks the whole string once per round, which is O(n × d) time with d at most nine, and O(n) space for the digit list.

Walk-through on `5361`. Round 1 gives `4250`. Round 2 gives `3140`. Round 3 gives `2030`. Round 4 gives `1020`. Round 5 gives `0010`. Round 6 gives `0000`. That is six rounds, and 6 is the largest digit.

## Take the largest digit

The round-by-round method says the answer is the largest digit, and that can be stated directly. A place holding digit d needs at least d deci-binary numbers, since each one adds at most one there. So the answer is at least the largest digit. The rounds show that many numbers always suffice. So the answer is exactly the largest digit.

Scan the string once and keep the biggest digit seen. That is O(n) time and O(1) space.
