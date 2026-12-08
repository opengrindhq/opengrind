## Count the 1s

The number has to be odd, so its last bit must be 1. Any 1 can take that spot. Once one 1 is at the end, the remaining bits should make the largest number they can. A larger number has its 1s further left, so every remaining 1 goes first and every 0 goes after them.

Count the 1s in the string. Call that count `ones`, and count the zeros too. The answer is `ones - 1` ones, then all the zeros, then a single 1. Nothing else is needed, because the two counts fix the answer.

Take `s = "1011"`. There are three 1s and one 0. Two 1s go first, the 0 comes next, and the last 1 closes the string:

`"11" + "0" + "1"` gives `"1101"`.

The other arrangements are worse. `"1110"` is even, and `"1011"` is smaller than `"1101"`.

Reading the string to count takes O(n) time. The answer is built in one pass from three runs, so it takes O(n) space for the output string, and nothing else is stored.
