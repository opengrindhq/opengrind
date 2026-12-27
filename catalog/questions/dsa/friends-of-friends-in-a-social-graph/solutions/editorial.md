## Breadth-first search from the source

Friends of friends are easy to collect. The hard part is that some of them don't count: a friend of your friend may be your direct friend too.

### Start with the direct way

Read the friendships once to find the source's direct friends. Then, for each direct friend, read the whole list again to find their friends. Drop the source and the direct friends from what you collected.

That is correct, but slow. A source can have nearly 100,000 direct friends, and there can be 200,000 friendships. That makes about 20 billion reads.

Most of those reads look at friendships of other people. So first give every user a list of their own friends. Read each friendship once and add it to both users' lists. Now finding someone's friends costs only as many reads as they have friends.

### Count the friendships to each user

Next, we need a clean way to leave out the direct friends. Give every user a count: the fewest friendships between them and the source. The source has 0 and its direct friends have 1. The answer is everyone whose count is exactly 2.

To get the counts right, hand them out in order: first everyone at 1, then everyone at 2, and so on. A queue, a line where the first to join is the first to leave, keeps that order. Take the user at the front and look at each friend. A friend with no count gets the front user's count plus 1 and joins the back. A friend who already has a count keeps it.

The picture below runs this on the fourth example. Watch what happens when user 1 looks at user 2. They are friends, but user 2 already has a 1, so it never gets a 2.

<figure data-figure="rings"></figure>

This walk, ring by ring outward from a start, is called breadth-first search, or BFS.

### Read the answer in number order

The walk met user 4 before user 3, but the answer must be in increasing order. So don't collect users as you meet them. When the walk is over, go through the counts from user 0 up and keep each 2.

<figure data-figure="collect"></figure>

Each user has one count, so nobody appears twice. In the first example, user 3 is a friend of both direct friends and is still listed once.

### Why the first count is right

Users leave the queue nearest first. Handling a user at count `d` only adds users at `d + 1`, behind everyone already waiting. So when a user gets a first count of `d + 1`, everyone handled later is at `d` or more. None of them can offer a shorter path.

This is why direct friends are safe. They all get their 1 while the source is handled, before any 2 is given out.

### The near miss

Suppose we collect the friends of every direct friend and remove only the source. The picture below runs that on the same example.

<figure data-figure="friends-kept"></figure>

Users 1 and 2 are each other's friends, so each one puts the other in. The smallest test for this is a triangle of three users who are all friends: the code returns `[1, 2]`, and the answer is empty.

You can repair it by removing the direct friends as well. That gives the right answer, and it is the same idea as stopping the walk after count 2. The counts have one advantage: they answer the same question for three friendships, or ten.

### Cost

Let `n` be the number of users and `m` the number of friendships. Building the lists reads each friendship once. The walk takes each user from the queue at most once, and follows each friendship at most twice, once from each end. The last pass reads `n` counts. The time is O(n + m).

The friend lists take O(n + m) space, and the counts and the queue take O(n).

The walk could stop as soon as it takes a user at count 2, since everyone new would be at 3. That saves work when the source has few friends. Building the lists still reads every friendship, so the total stays O(n + m).
