## One pass with a best user per department

Finding the most recent user is easy when there is one department. Here the departments are mixed together, and each one needs its own winner.

The simplest way takes one department at a time. Read the whole list, look only at that department's users, and keep the highest time. Then read the whole list again for the next department. It is correct, but every pass skips over all the other departments' users. With 100,000 users in tens of thousands of departments, that is billions of reads. It takes O(n × d) time for `n` users and `d` departments.

Now look at one user, cy in ops. Cy competes only with other ops users. And among the ops users already read, only the best one matters, because cy must beat that one to win. So each user needs a single comparison.

Whoever loses it is out for good. The winner is in the same department and beats the loser whatever comes later.

So keep a table with one entry for each department: the index of its best user so far. Read the users once. For each one:

1. Look up the user's department in the table.
2. If it isn't there, this user is the best so far. Add the entry.
3. If it is, compare the two times. Replace the entry only when the new time is higher.

The picture below runs this on the fourth example, which is the first example with one more user, fay. Watch the names: every comparison crosses out one user. At the end, one user in each department is left, and the table holds exactly those.

<figure data-figure="one-pass"></figure>

A table that finds an entry by its key, here the department, is called a hash map.

### Why the order comes out right

A department joins the end of the table when its first user is read. When a better user turns up, the entry changes but keeps its place. So reading the table from start to end gives the departments in order of first appearance.

Python's dictionaries and JavaScript's `Map` keep that order. In Java, use a `LinkedHashMap`. In C++, an `unordered_map` has no order, so the code keeps the departments in a second list, `order`.

### Ties go to the first user

Users are read from left to right, so the entry already holds the earlier one. An equal time must leave it alone. That is why the comparison is "higher", not "higher or equal".

The picture below runs the version with "higher or equal" on three users with times 1, 6 and 6. It is right until the last user.

<figure data-figure="later-tie"></figure>

### Cost

Each user costs one lookup, one comparison and at most one write. Each takes constant time on average, so the pass is O(n) time. The table has one entry for each department, so it takes O(d) space. If every user has their own department, that is O(n).
