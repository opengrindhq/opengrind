def find_maximum_number(k: int, x: int) -> int:
    def total_price(num: int) -> int:
        # Bit positions count from 1 at the lowest bit. Numbers 0..num with the bit of place value 2^(position-1)
        # set: each whole block of 2 * half numbers gives half of its numbers, then the leftover part adds the rest.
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
        if total_price(mid) <= k:
            low = mid
        else:
            high = mid - 1
    return low
