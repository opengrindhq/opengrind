## Each truck drives to its last stop

Every bag takes one minute, whichever truck collects it. So the bags add a fixed total: the sum of the lengths of all the strings.

The driving is the part that needs thought. A truck starts at house 0 and collects every bag of its kind on the way. It only needs to go as far as the last house that holds its kind, and it never has to come back. So each kind costs one distance: the number of minutes from house 0 to its last house.

To get those distances, first find the last house for each kind by scanning the houses once. Then build the distance from house 0 to each house as a running total of the roads. Add the distance for every kind that appears.

On the first example, `garbage = ["M", "GG", "P"]` and `travel = [5, 1]`:

| Kind | Last house | Drive from house 0 | Bags | Minutes |
|---|---|---|---|---|
| Metal | 0 | 0 | 1 | 1 |
| Glass | 1 | 5 | 2 | 7 |
| Paper | 2 | 5 + 1 = 6 | 1 | 7 |

The total is 1 + 7 + 7 = 15.

The scan over the houses and the running total each take O(n) time. The running total takes O(n) space for the distances. Adding the three answers is constant work.
