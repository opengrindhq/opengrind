def reconstruct_queue(people: list[list[int]]) -> list[list[int]]:
    queue: list[list[int]] = []
    for height, ahead in sorted(people, key=lambda p: (-p[0], p[1])):
        # Try slots from the front. Count the taller-or-equal people in front of each slot from scratch.
        for slot in range(len(queue) + 1):
            count = sum(1 for other in queue[:slot] if other[0] >= height)
            if count == ahead:
                queue.insert(slot, [height, ahead])
                break
    return queue
