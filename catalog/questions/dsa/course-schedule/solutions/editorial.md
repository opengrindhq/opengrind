## Search from every course

For each course, follow the courses that unlock after it. If the walk returns to the starting course, that course sits in a loop and the answer is false. If no course returns to itself, every course can be finished. This is correct, and it catches any loop, since every loop passes through some course that reaches itself.

Each search may visit most of the graph, and the searches repeat that work for every course. The worst case is about V * (V + E), roughly 14 million steps at 2000 courses and 5000 pairs. That is fast enough at these sizes. The queue version does the same job in linear time, which matters only when the limits grow.

## Take free courses off a queue

Count, for each course, how many prerequisites it still waits on. Queue every course that waits on nothing. Take a course off the queue and count it as finished. For each course it unlocks, reduce that course's wait by one. A course whose wait reaches zero joins the queue.

Take the courses 0 to 3 with prerequisites [2, 0], [3, 1] and [3, 2]. Courses 0 and 1 start free. Taking 1 leaves course 3 waiting on 2 only. Taking 0 frees course 2. Taking 2 frees course 3. Taking 3 gives four finished courses out of four, so the answer is true.

If a loop exists, its courses never reach zero, so they are never queued. The finished count falls short of the number of courses, and the answer is false.

The time is O(V + E), where V is the number of courses and E the number of pairs. Each pair is looked at once, and each course enters the queue once. The extra space is O(V + E) for the lists.
