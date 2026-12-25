def count_equal_subarrays(arr: list[int]) -> int:
    # Wrong on purpose: the balance 0 at the front, before any value, is never counted.
    seen = {}
    balance = 0
    count = 0
    for x in arr:
        balance += 1 if x == 1 else -1
        before = seen.get(balance, 0)  # earlier points with this balance
        count += before
        seen[balance] = before + 1
    return count
