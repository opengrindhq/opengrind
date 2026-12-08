def max_potholes_fixed(road: str, budget: int) -> int:
    # Wrong on purpose: fix the shortest runs first.
    runs = sorted(len(r) for r in road.split('.') if r)
    total = 0
    left = budget
    for length in runs:
        if left >= length + 1:
            total += length
            left -= length + 1
        else:
            if left >= 2:
                total += left - 1
            break
    return total
