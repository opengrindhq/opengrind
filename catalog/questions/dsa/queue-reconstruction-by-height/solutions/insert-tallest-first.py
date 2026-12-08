def reconstruct_queue(people: list[list[int]]) -> list[list[int]]:
    queue: list[list[int]] = []
    for height, ahead in sorted(people, key=lambda p: (-p[0], p[1])):
        # Everyone already placed is at least as tall, so the count is exactly the slot index.
        queue.insert(ahead, [height, ahead])
    return queue
