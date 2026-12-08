## Join the emails that share an account

Think of each email address as a stop. Every account ties its emails together, so the emails of one person form one connected group. The question is how to keep track of the groups while the accounts arrive in any order.

A disjoint-set structure does this. Each email starts in its own group. Joining two groups means pointing one group's root at the other's. Finding an email's group means following the roots up to the top, with a little path shortening on the way.

For each account, join its first email to each of its other emails. Two emails in one account then share a root. When every account is done, group the emails by their root, sort each group, and put the owner's name in front.

Walk through the first example. The first Iris account joins iris@a.org and iris_work@a.org. The second joins iris2@a.org to iris@a.org, which brings the two Iris groups together. Omar's email is alone in its own group. The Iris group sorts to iris2@a.org, iris@a.org, iris_work@a.org, and Omar's stays as it is.

Complexity: let E be the total number of email entries over all accounts. Each join and lookup is nearly constant time, so the unions take about O(E) time. Sorting the groups takes O(E log E). Space is O(E) for the structure and the answer.

The approach that joins each account's emails one at a time, merging whole groups whenever they meet, is the one to remember. Joining only to whichever group a new account touches first misses the case where that account links two groups.
