## Check each minute in turn

Start at minute 1 and count the trips every bus has finished by that minute. A bus with time `x` has finished `t // x` trips by minute `t`. Stop at the first minute where the total reaches the target.

This is correct, but the answer can be as large as 10^14, so it can take that many checks. Each check costs O(n). The time is O(answer · n), and the space is O(1).

## Binary search on the answer

The trip count never goes down as time goes up. So the question "are there enough trips by minute `t`?" is no for every small `t` and yes for every large `t`. That lets you search for the boundary.

Set the range from 1 to the time the fastest bus would need to do every trip alone, `min(time) * totalTrips`. That upper end is always enough. Test the middle of the range by counting trips. If the count reaches the target, the answer is at or below the middle, so keep the lower half. Otherwise keep the upper half. The range halves each step.

On the first example, `time = [2, 3]` and the target is 5. Testing minute 5 gives `5 // 2 + 5 // 3 = 2 + 1 = 3` trips, too few. Testing minute 6 gives `3 + 2 = 5`, enough. The search ends at 6.

The search takes about log₂ of the range steps, and each step counts trips for all n buses. So the time is O(n · log(min(time) · totalTrips)), and the space is O(1).
