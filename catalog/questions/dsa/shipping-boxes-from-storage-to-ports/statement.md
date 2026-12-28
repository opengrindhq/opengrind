A ship starts at a storage depot. Boxes wait there in a queue, and the ship must deliver them in queue order. Box `i` is `boxes[i] = [port, weight]`: the port it must reach and how heavy it is. Ports are numbered from 1 to `ports_count`.

The ship works in loads. Each load takes the next few boxes from the front of the queue, as many or as few as the ship chooses. A load can hold at most `max_boxes` boxes, and their weights can add up to at most `max_weight`.

The ship visits the ports of a load's boxes in queue order, then returns to storage. A trip is one leg of travel: from storage to the first port, from one port to a different port, or from the last port back to storage. If the next box goes to the port the ship is already at, it is handed over with no trip.

Return the fewest trips that deliver every box and end back at storage.

<figure data-figure="question"></figure>

## Constraints

- `1 <= boxes.length <= 10^5`
- `1 <= ports_count, max_boxes, max_weight <= 10^5`
- Each box has `1 <= port <= ports_count` and `1 <= weight <= max_weight`.
