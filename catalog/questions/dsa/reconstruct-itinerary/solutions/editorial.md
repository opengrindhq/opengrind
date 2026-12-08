## Walk with a stack and record dead ends

Store each airport's onward destinations so the smallest one sits last in its list. That lets the smallest be taken off the end in constant time. Then walk from `JFK` with a stack that starts holding `JFK`. Look at the airport on top. If it still has an unused ticket, push its smallest remaining destination. If it has none, it is a dead end: move it to the answer and pop it off the stack.

The first airport to run dry must be the final stop of the trip, because the walk can only get stuck there. Any airport that runs dry later closes a loop that was entered earlier. The answer is recorded from the end backwards, so reversing it gives the trip in order, with each loop spliced in where it belongs.

Walk through `[["JFK","SEA"],["SEA","DFW"],["DFW","JFK"],["JFK","DFW"]]`. From JFK the smallest ticket goes to DFW, so the walk goes JFK, DFW, JFK, then SEA, then DFW. The DFW on top has no tickets left, so it goes into the answer first. Then SEA, then the second JFK, then the first DFW, then the first JFK. Reversed, the answer is `JFK, DFW, JFK, SEA, DFW`.

Sorting the tickets takes O(E log E) time for E tickets. The walk itself touches each ticket once, so it is O(E). The space is O(E) for the lists and the stack.
