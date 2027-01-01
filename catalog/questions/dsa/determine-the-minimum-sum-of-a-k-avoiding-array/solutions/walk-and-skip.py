def minimum_sum(n: int, k: int) -> int:
    taken: set[int] = set()
    total = 0
    need = n
    x = 1
    while need > 0:
        partner = k - x  # the only number that adds up to k with x
        if partner not in taken:
            taken.add(x)
            total += x
            need -= 1
        x += 1
    return total
