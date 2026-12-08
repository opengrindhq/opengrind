def max_containers(n: int, w: int, max_weight: int) -> int:
    # Wrong on purpose: forgets that the deck has only n * n cells.
    return max_weight // w
