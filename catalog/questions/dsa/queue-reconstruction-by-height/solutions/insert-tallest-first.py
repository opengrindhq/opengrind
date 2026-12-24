def reconstruct_queue(people: list[list[int]]) -> list[list[int]]:
    # Tallest first. Among equals, the smaller count first.
    order = sorted(people, key=lambda p: (-p[0], p[1]))
    queue: list[list[int]] = []
    for height, ahead in order:
        # Everyone already placed is at least as tall, so the count is exactly the index.
        queue.insert(ahead, [height, ahead])
    return queue
