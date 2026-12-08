Every way of cutting the rod starts with a first piece. Whatever is left is a shorter rod, and it can be cut in the same ways. So the best total for a rod is the best of: the first piece's price plus the best total for the rest.

**Try every first piece.** For each length `k` the first piece can take, add its price to the best total for the rod that remains, and keep the best. This is correct, but the same shorter rods are priced again and again, so the time grows exponentially with the length.

**Best total for each length.** Keep a table where entry `size` is the best total for a rod of that length. Fill it from length 1 up to the full rod. Each entry tries every first piece `k` from 1 up to `size`, and adds `price[k - 1]` to the entry for `size - k`. Entry zero is 0, so the whole rod is also tried when `k` equals `size`. The time is O(length^2), and the space is O(length).

**Walkthrough.** Take length 5 and prices `[2, 3, 7, 4, 1]`. The table for lengths 1 to 5 reads 2, 4, 7, 9, 11. For length 5, a 1-inch first piece gives 2 + 9 = 11, a 3-inch first piece gives 7 + 4 = 11, and selling the whole rod gives 1. The best total is 11.
