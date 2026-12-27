## Walk from the last car with a stack of candidates

One pair of cars is easy. Divide the gap between them by the difference in their speeds. A gap of 10 metres, closed at 5 metres a second, takes 2 seconds.

The trouble is that the car ahead may not keep its speed. If it runs into a slower car first, it slows down, and our sum is wrong. The picture below shows this with three cars of the fourth example.

<figure data-figure="joined-first"></figure>

**So a meeting with a car counts only if it happens before that car joins another one.** To check that, we need the answer of every car ahead first. So work from the front car back.

### Ask every car ahead

For each car, ask the cars ahead one by one, nearest first. Skip a car that isn't slower than ours, because we never reach it. Skip a car that joins another one before we get there. The first car left gives the answer.

This is correct, but it can be slow. When every car is slower than the one ahead of it, each car asks every car ahead and finds nothing. For 100,000 cars that is about 5 billion questions, or O(n²) time.

### Skip a car once, and drop it for good

Look at who skips whom. In the next picture, car 2 is slower than car 3 and never reaches it. Now car 1 comes from behind.

<figure data-figure="slower-between"></figure>

It can't pass car 2, so it hits car 2 first. No car behind car 2 ever needs to ask about car 3.

The other skip works the same way. In the first picture, car 4 has joined car 5 before car 3 arrives. A car behind car 3 can't pass it, so it would come even later. Car 4 is gone for that car too.

So a car that is skipped once can be dropped for every car behind. Keep the cars still worth asking in a pile, the nearest on top. Each new car asks the top one. It drops that car and asks the next, or it takes its answer and stops. Then it goes on top itself.

The picture below runs this on the fourth example. Watch the columns of the grid: when a car is dropped, the rest of its column is crossed out.

<figure data-figure="walk"></figure>

A pile where we add and remove only at the top is a stack. From top to bottom, each car here is slower than the one above it, so this is called a monotonic stack.

### Why it's correct

A dropped car can't be the answer for any car behind, so dropping loses nothing. The car that stays on top is slower than ours, and it hasn't joined anyone when we arrive. So that meeting is real. Cars deeper in the pile are further ahead, and our car would have to pass the top one to reach them.

The near miss is to use the car directly ahead at its starting speed. On `merged-fleet-ahead`, `cars = [[1, 2], [2, 5], [3, 1]]`. Car 0 is slower than car 1, so that version returns -1 for it. But car 1 joins a slow car first, and car 0 catches them after 2 seconds.

### Cost

Each question either drops a car or ends the search. A car goes on the stack once and is dropped at most once, so there are at most about `2n` questions. That is O(n) time. The stack and the answers take O(n) space.
