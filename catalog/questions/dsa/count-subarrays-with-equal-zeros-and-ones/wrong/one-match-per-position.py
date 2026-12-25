def count_equal_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: adds 1 when a balance comes back, instead of 1 for each earlier time.
    seen = {0}
    balance = 0
    count = 0
    for x in arr:
        balance += 1 if x == 1 else -1
        if balance in seen:
            count += 1
        seen.add(balance)
    return count
