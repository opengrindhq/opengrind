def find_integers(n: int) -> int:
    count = 0
    for x in range(n + 1):
        if x & (x >> 1) == 0:
            count += 1
    return count
