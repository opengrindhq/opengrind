def get_maximum_generated(n: int) -> int:
    def value(k: int) -> int:
        if k <= 1:
            return k
        if k % 2 == 0:
            return value(k // 2)
        return value(k // 2) + value(k // 2 + 1)

    return max(value(k) for k in range(n + 1))
