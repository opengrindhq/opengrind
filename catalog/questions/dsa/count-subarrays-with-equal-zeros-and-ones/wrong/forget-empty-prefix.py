def count_equal_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: the running total 0 before the first element is never counted.
    seen = {}
    balance = 0
    total = 0
    for x in arr:
        balance += 1 if x == 1 else -1
        total += seen.get(balance, 0)
        seen[balance] = seen.get(balance, 0) + 1
    return total
