def multiply_overflows(a: int, b: int) -> bool:
    low, top = -2147483648, 2147483647
    if a == 0 or b == 0:
        return False
    if a == low or b == low:
        # Only low times 1 fits. Past here, abs is safe in 32 bits.
        return a != 1 and b != 1
    count, size = min(abs(a), abs(b)), max(abs(a), abs(b))
    total = 0
    if (a < 0) == (b < 0):
        for copy in range(1, count + 1):
            room = top - total
            if size > room:
                return True
            total += size
    else:
        for copy in range(1, count + 1):
            room = low - total
            if -size < room:
                return True
            total -= size
    return False
