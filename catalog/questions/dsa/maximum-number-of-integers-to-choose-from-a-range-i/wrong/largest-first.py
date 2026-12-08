def max_count(banned: list[int], n: int, max_sum: int) -> int:
    # Wrong on purpose: takes the largest available numbers first.
    blocked = set(banned)
    total, count = 0, 0
    for x in range(n, 0, -1):
        if x in blocked:
            continue
        if total + x > max_sum:
            break
        total += x
        count += 1
    return count
