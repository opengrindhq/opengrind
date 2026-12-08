def minimum_operations_to_make_equal(x: int, y: int) -> int:
    memo = {}

    def fewest(value: int) -> int:
        # Dividing never raises the value, so at or below y only adding 1 helps.
        if value <= y:
            return y - value
        if value in memo:
            return memo[value]
        best = value - y
        for d in (11, 5):
            low = value // d
            for target in (low, low + 1):
                if target == 0:
                    continue
                steps = abs(value - target * d) + 1
                best = min(best, steps + fewest(target))
        memo[value] = best
        return best

    return fewest(x)
