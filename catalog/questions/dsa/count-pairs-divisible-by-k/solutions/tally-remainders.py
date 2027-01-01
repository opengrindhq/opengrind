def count_pairs(arr: list[int], k: int) -> int:
    seen = {}  # remainder -> how many earlier values leave it
    total = 0
    for x in arr:
        r = x % k
        need = (k - r) % k  # the outer % k turns k into 0 when r is 0
        partners = seen.get(need, 0)
        total += partners
        seen[r] = seen.get(r, 0) + 1
    return total
