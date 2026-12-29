def minimum_operations_to_make_equal(x: int, y: int) -> int:
    memo = {}

    def fewest(value: int) -> int:
        # Dividing never raises the value, so at or below y only adding 1 helps.
        if value <= y:
            return y - value
        if value in memo:
            return memo[value]
        walk = value - y
        best = walk
        for d in (11, 5):
            low = value // d
            for target in (low, low + 1):
                if target == 0:
                    continue
                multiple = target * d
                steps = abs(value - multiple)
                reach = steps + 1  # walk to the multiple, then divide
                after = fewest(target)
                total = reach + after
                best = min(best, total)
        memo[value] = best
        return best

    result = fewest(x)
    return result
