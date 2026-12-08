def count_equal_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: adds 1 for a repeated total, instead of one pair per earlier match.
    seen = {0}
    balance = 0
    total = 0
    for x in arr:
        balance += 1 if x == 1 else -1
        if balance in seen:
            total += 1
        seen.add(balance)
    return total
