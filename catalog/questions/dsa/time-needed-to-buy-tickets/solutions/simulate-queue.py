def time_required_to_buy(tickets: list[int], k: int) -> int:
    queue = [[i, t] for i, t in enumerate(tickets)]
    head = 0
    seconds = 0
    while True:
        person, left = queue[head]
        head += 1
        seconds += 1
        if person == k and left == 1:
            return seconds
        if left > 1:
            queue.append([person, left - 1])
