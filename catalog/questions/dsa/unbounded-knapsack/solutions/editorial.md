Think of the bag as shrinking. The best value for a bag of size `c` is either nothing, or one copy of an item that fits plus the best value for the room that copy leaves.

**Try every first pick.** Pick an item type that fits, add its value, and solve the smaller bag the same way. Try every pick and keep the best. This is correct, because every packing starts with some item. But the same smaller bags get solved again and again, so the time explodes as the capacity grows.

**Best value for each capacity.** Keep a table `best`, where `best[c]` is the most value for a bag of size `c`. Fill it from size 0 up to the capacity. Start each entry at the entry one size smaller, since anything that fits in a smaller bag still fits in a bigger one. Then, for each item that fits, compare with its value plus `best[c - weight]`. Copies are unlimited, so `best[c - weight]` may already include that same item. The time is O(n * capacity), and the space is O(capacity).

**Walkthrough.** Take values `[3, 8, 9]`, weights `[1, 4, 5]`, and capacity 7. The table for sizes 0 to 7 reads 0, 3, 6, 9, 12, 15, 18, 21. At size 7, the weight-4 item gives 8 + 9 = 17, and the weight-5 item gives 9 + 6 = 15. The weight-1 item wins with 21, which is seven copies.
