A bus has a weight limit of 1000 kg. Riders board in turn order, given by `queue_no`: the rider with the lowest `queue_no` boards first, and `queue_no` is unique. Each row of `bus_queue` is one rider. `rider_name` is the rider's name. `weight_kg` is the rider's weight in whole kilograms. It is always above zero and never NULL.

A rider fits when the combined weight of everyone who boarded up to and including that rider is at most 1000 kg. The limit is inclusive, so a combined weight of exactly 1000 kg fits. Boarding stops at the first rider whose arrival takes the combined weight over 1000 kg, and no rider after that one boards.

Return the last rider who boards, together with the combined weight of everyone up to and including that rider. If the first rider already takes the combined weight over 1000 kg, nobody boards and nothing is returned. If the table is empty, nothing is returned. If the combined weight of everyone stays within 1000 kg, the last rider in the queue is returned.

## Output

Two columns: `rider_name`, and `boarded_total_kg`, the combined weight of everyone up to and including that rider, in whole kilograms. One row for the last rider who boards, or no rows at all. The rows can come in any order.
