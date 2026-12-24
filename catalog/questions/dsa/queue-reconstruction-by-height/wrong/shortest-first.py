def reconstruct_queue(people: list[list[int]]) -> list[list[int]]:
    order = sorted(people, key=lambda p: (p[0], p[1]))
    queue: list[list[int]] = []
    for height, ahead in order:
        queue.insert(ahead, [height, ahead])
    return queue
