def minimum_possible_sum(n: int, target: int) -> int:
    taken = set()
    total = 0
    value = 1
    while len(taken) < n:
        partner = target - value
        if partner not in taken:  # nothing kept so far makes the target with this value
            taken.add(value)
            total += value
        value += 1
    return total % (10**9 + 7)
