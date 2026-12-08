## Sort both lists and slide

A choice is a download alone, a game alone, or one download with one game. Checking every download against every game is correct, but that is up to 10 billion checks at the limits, so it's too slow.

Sort the downloads and the games, both ascending. First find the best total. For each download, the best game to pair with it is the largest game that still fits, which means a total at most `capacity`. As the downloads grow, that limit shrinks, so the game index only moves down. The lone items are checked too: the largest download and the largest game that fit on their own.

Once the best total is known, count. A download pairs to the best total with a game of size `best - download`, so count those games with a map of sizes. Then add one for each download and each game that equals the best by itself.

On the first example, `downloads = [3, 7, 2]`, `games = [5, 4]`, `capacity = 10`. Sorted, the downloads are [2, 3, 7] and the games are [4, 5]. The best lone item is 7. The game index starts at 5. Download 2 with game 5 makes 7, not better. Download 3 with game 5 makes 8, so the best is 8. Download 7 with game 5 makes 12, too big, and with game 4 makes 11, also too big, so no game fits. The only choice that reaches 8 is 3 with 5, so the answer is 1.

Time is O(n log n + m log m) for the sorts, then O(n + m) for the sweep and the count. Space is O(n + m) for the sorted copies and the map of game sizes.
