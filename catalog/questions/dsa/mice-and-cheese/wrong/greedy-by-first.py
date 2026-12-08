def mice_and_cheese(reward1: list[int], reward2: list[int], k: int) -> int:
    # Wrong on purpose: the first mouse takes the cheeses it values most, ignoring the second mouse.
    order = sorted(range(len(reward1)), key=lambda i: reward1[i], reverse=True)
    first = set(order[:k])
    return sum(reward1[i] if i in first else reward2[i] for i in range(len(reward1)))
