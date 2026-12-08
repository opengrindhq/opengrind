def minimal_k_sum(nums: list[int], k: int) -> int:
    taken = set(nums)
    total = 0
    candidate = 1
    while k > 0:
        if candidate not in taken:
            total += candidate
            k -= 1
        candidate += 1
    return total
