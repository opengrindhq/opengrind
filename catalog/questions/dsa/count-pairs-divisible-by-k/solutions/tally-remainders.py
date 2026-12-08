def count_pairs(arr: list[int], k: int) -> int:
    seen = {}
    total = 0
    for x in arr:
        r = x % k
        need = (k - r) % k
        total += seen.get(need, 0)
        seen[r] = seen.get(r, 0) + 1
    return total
