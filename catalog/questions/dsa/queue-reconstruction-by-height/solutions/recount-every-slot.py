def reconstruct_queue(people: list[list[int]]) -> list[list[int]]:
    # Tallest first. Among equals, the smaller count first.
    order = sorted(people, key=lambda p: (-p[0], p[1]))
    queue: list[list[int]] = []
    for height, ahead in order:
        # Try each slot from the front, and count from scratch the people it would put in front.
        for slot in range(len(queue) + 1):
            count = sum(1 for other in queue[:slot] if other[0] >= height)
            if count == ahead:
                queue.insert(slot, [height, ahead])
                break
    return queue
