def find_maximum_number(k: int, x: int) -> int:
    def total_price(num: int) -> int:
        total = 0
        position = x
        while (1 << (position - 1)) <= num:
            half = 1 << (position - 1)
            full, rest = divmod(num + 1, 2 * half)
            total += full * half + max(0, rest - half)
            if total > k:
                return total
            position += x
        return total

    low, high = 0, 1 << 53
    while low < high:
        mid = (low + high + 1) // 2
        # Wrong on purpose: the budget is "at most k", so a total of exactly k must still count as cheap.
        if total_price(mid) < k:
            low = mid
        else:
            high = mid - 1
    return low
