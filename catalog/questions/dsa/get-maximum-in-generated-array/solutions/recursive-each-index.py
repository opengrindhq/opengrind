def get_maximum_generated(n: int) -> int:
    def value(k: int) -> int:
        if k <= 1:
            return k  # indexes 0 and 1 hold 0 and 1
        half = k // 2
        if k % 2 == 0:
            total = value(half)
        else:
            after = half + 1
            first = value(half)
            second = value(after)
            total = first + second
        return total

    return max(value(k) for k in range(n + 1))
