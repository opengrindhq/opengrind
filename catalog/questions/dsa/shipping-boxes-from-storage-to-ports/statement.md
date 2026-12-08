A ship starts at a storage depot. Boxes wait there in a queue, and the ship must deliver them in the order they stand in the queue. Box `i` is `boxes[i]`, written as `[port, weight]`: the port it must reach and how heavy it is. The ports are numbered from 1 to `ports_count`.

The ship has two limits for each load: it can carry at most `max_boxes` boxes, and their weights can add up to at most `max_weight`.

The ship works in loads. Each load takes the next few boxes from the front of the queue, as many or as few as the ship chooses, as long as the load fits both limits. The ship then visits the ports of that load's boxes, one after another in queue order, and comes back to storage. A trip is one leg of travel: storage to the first port, from one port to a different port, or from the last port back to storage. If the ship is already at the port a box needs, that box is handed over without moving.

The ship must end at storage after the last box is delivered. Return the fewest trips needed to deliver every box.

## Constraints

- `1 <= boxes.length <= 10^5`
- `1 <= ports_count, max_boxes, max_weight <= 10^5`
- Each box has `1 <= port <= ports_count` and `1 <= weight <= max_weight`.
