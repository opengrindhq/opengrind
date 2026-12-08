def minimum_possible_sum(n: int, target: int) -> int:
    taken = set()
    total = 0
    value = 1
    while len(taken) < n:
        if target - value not in taken:
            taken.add(value)
            total += value
        value += 1
    return total % (10**9 + 7)
