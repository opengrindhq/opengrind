## Check every pair of ranges

Take one range from the first list and one from the second. They share a part exactly when the later of the two starts is no bigger than the earlier of the two ends. The shared part runs from the later start to the earlier end.

Try every pair, and keep the shared parts. This is right, and it is simple. Each list has at most 1,000 ranges, so there are at most a million pairs, which is fast enough at these limits. Its time is O(n × m), where n and m are the sizes of the two lists.

## Walk both lists with one index each

Both lists are sorted, and their ranges do not overlap. So the two lists can be walked together.

Compare the current range of each list. Record their shared part if there is one. Then move past whichever range ends first. A range that ends first cannot meet any later range from the other list, because every later range starts after it. The other range stays current, since it may still meet the next range.

Stop when either list runs out. Nothing after that can be shared.

Walk through example 1, `first_list = [[1, 4], [6, 9]]` and `second_list = [[2, 7]]`:

| First range | Second range | Shared part | Ends first | Move |
|---|---|---|---|---|
| [1, 4] | [2, 7] | [2, 4] | [1, 4], since 4 < 7 | first list |
| [6, 9] | [2, 7] | [6, 7] | [2, 7], since 7 < 9 | second list |

The second list is now used up, so the walk stops. The answer is `[[2, 4], [6, 7]]`.

Each step moves one index forward, so the walk is O(n + m) time. The output list is the only other storage.
