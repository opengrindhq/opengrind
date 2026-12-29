def min_cost(nums: list[int]) -> int:
    def cheapest(rest):
        # The least total that empties `rest`, found by trying every element a round can leave.
        if len(rest) < 3:
            return max(rest)
        best = None
        for i in range(3):
            kept = rest[i]
            one, two = rest[:i] + rest[i + 1:3]
            pay = max(one, two)
            left = [kept] + rest[3:]
            after = cheapest(left)
            total = pay + after
            if best is None or total < best:
                best = total
        return best

    result = cheapest(nums)
    return result
