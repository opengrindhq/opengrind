## Augmenting searches from each student

Giving a student a job they like is easy. The hard part is that a later student may like only that one.

You could try every way to hand out the jobs. Each student gets one of N jobs or none, so there are up to (N + 1)^M ways. With 200 students that is hopeless.

A single pass is much faster. Go down the rows and give each student the first free job they like. The picture below runs that on the last example. Watch what the first two students leave for the others.

<figure data-figure="first-free"></figure>

It places 2 students, but 3 is possible. Student 0 took the only job student 2 likes, though job 1 would have done just as well.

### Let the holder move

So a held job is not a dead end. If its holder can take another job, it becomes free.

The holder's other job may be held too. Then ask that holder, and so on, until someone likes a free job. The picture below shows one such chain, as the code changes who holds each job. Stop when two students have a job, and follow the arrows from student 2. Then watch the jobs change hands, starting at the free end.

<figure data-figure="chain"></figure>

The chain runs from a student with no job to a free job. Along it, wanted and held take turns, and it starts and ends with wanted. So there is always one more wanted than held. Swap the two, and one more student has a job. Such a chain is called an augmenting path.

### One question, asked again and again

"Can this student get a job, moving others if needed?" Asking a holder to move is the same question. So one function, `try_student`, calls itself.

Give each student one turn, and count the turns that work. This is Kuhn's algorithm for maximum bipartite matching. The picture below shows all four turns. A held job is the blue cell in its column.

<figure data-figure="ask-holder"></figure>

### Ask for each job once per turn

The list `visited` marks the jobs asked for in this turn. In example 3, everyone likes only job 0. Student 1 asks for it, so student 0 is asked to move. Without `visited`, student 0 asks for job 0 again, finds they hold it themselves, and never stops.

The list must start empty on every turn. In the last example, student 0's own turn marks job 0. Keep that mark, and student 2 can't even ask for it. The answer comes out as 2.

### Why the answer is the largest

A turn that works never takes a job away without giving another. A turn that fails proves that someone must be left out. The picture below replays the run, one whole turn at each step. Its last step, student 3's turn, shows why.

<figure data-figure="left-out"></figure>

This holds for any failed turn. Every job these students like was asked for, and each is held by one of them. So the group has one student more than it has jobs.

It stays that way. A later search that enters the group finds no free job there, so it changes nothing inside. That is why one turn each is enough. In the end, the failed groups together have one student too many for each student left out. No other plan can leave out fewer.

### Cost

In one turn each job is asked for at most once, so each student is asked at most once. Each reads one row of N cells, so a turn takes O(M × N) time. With M turns, that is O(M² × N), at most 8 million steps here.

The holders and `visited` take N entries each, and the nested calls go at most M deep. That is O(M + N) space.
