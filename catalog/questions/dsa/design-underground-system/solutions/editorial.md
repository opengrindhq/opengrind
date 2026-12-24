## Keep every trip and scan on each query

A tap-out says where and when a rider leaves. It doesn't say where or when they came in. So the system has to remember each tap-in until its tap-out arrives.

Keep a hash map from rider id to the station and time of the tap-in. A hash map finds the value stored under a key in one step on average. At the tap-out, look the rider up, subtract the two times, and take the rider out of the map.

What do we do with the finished trip? The simplest answer is to keep it in a list. A question then reads the whole list, picks the trips that went the asked way, and averages them.

The picture below runs the first example, one call per step. Watch the brace on each question: it covers every trip.

<figure data-figure="scan"></figure>

The answers are correct, but the last question repeats all the work of the first. With 20,000 calls, 5,000 trips could be followed by 10,000 questions. That is 50 million trips read.

A question takes O(n) time, for n finished trips. A tap takes O(1) on average. The space is O(n) for the trips, plus the riders inside.

## Running totals for each ordered pair

An average is a sum divided by a count. So a finished trip matters only through the time it adds to the sum, and the one it adds to the count.

Keep those two numbers for each pair of stations, in a second hash map. A tap-out adds its trip to the pair's entry, and the trip itself can be forgotten. A question reads one entry and divides.

The picture below runs the same calls. Watch each trip on the line of time: once its time is in an entry, it is crossed out and never read again.

<figure data-figure="totals"></figure>

### Why it is correct

Each finished trip is added once, at its tap-out, to the entry of its own pair. So an entry always holds the sum and count of all finished trips that way. Those are the numbers the scan would have added up.

We can't keep only the average. If the average is 8, a new trip of 5 moves it by an amount that depends on how many trips came before. The count is needed too.

### The traps

- **Direction.** The key is the start and then the end, in that order. On the test `both-ways`, one trip takes 4 and the trip back takes 10. A shared entry answers 7 to both questions.
- **The fraction.** On `uneven-split`, the trips take 2, 5 and 6. The average is 13 ÷ 3, about 4.33, and whole-number division returns 4.
- **A second ride.** On `rider-repeats`, rider 1 rides twice. The second tap-in must replace the first, or the second trip comes out as 8 instead of 5.
- **Joined names.** C++, Java and JavaScript join the two names into one key. Put a comma between them. Without it, A to BC and AB to C share the key ABC.

### Cost

Every call does a few hash map steps and a little arithmetic, so each takes O(1) time on average. The space is O(riders + pairs): one note for each rider inside, and two numbers for each pair that has a finished trip. More trips between the same stations need no more space.

A sum can reach 10,000 trips × almost 1,000,000, about 10 billion. That is too large for a 32-bit integer, so keep it in 64 bits: `long long` in C++, `long` in Java.
