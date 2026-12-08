def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    # Bit i of `group` says which group person i + 1 is in. Try every split.
    for group in range(1 << n):
        if all(((group >> (a - 1)) & 1) != ((group >> (b - 1)) & 1) for a, b in dislikes):
            return True
    return False
