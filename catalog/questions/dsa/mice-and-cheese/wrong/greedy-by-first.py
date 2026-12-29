def mice_and_cheese(reward1: list[int], reward2: list[int], k: int) -> int:
    # Wrong on purpose: the first mouse takes the cheeses it values most, ignoring the second mouse.
    order = sorted(range(len(reward1)), key=lambda i: reward1[i], reverse=True)
    total = 0
    for place in range(len(order)):
        cheese = order[place]
        if place < k:
            points = reward1[cheese]
        else:
            points = reward2[cheese]
        total += points
    return total
