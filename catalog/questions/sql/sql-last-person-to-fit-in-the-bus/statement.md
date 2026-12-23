A bus can carry at most 1000 kg. Each row of `bus_queue` is one rider waiting for it. `queue_no` is the rider's place in line and is unique. `weight_kg` is the rider's weight in whole kilograms, always above zero. No column can be NULL.

Riders board one at a time, lowest `queue_no` first. A rider boards if everyone aboard, that rider included, weighs at most 1000 kg together. Exactly 1000 kg is allowed. Boarding stops at the first rider who doesn't fit, and nobody after that rider boards, however light.

Return the last rider who boards, and the combined weight of everyone aboard at that point. If nobody boards, or the table is empty, return no rows.

## Output

Two columns: `rider_name` and `boarded_total_kg`, the combined weight in whole kilograms. There is at most one row.
