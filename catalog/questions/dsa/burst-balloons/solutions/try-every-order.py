def max_coins(nums: list[int]) -> int:
    def solve(items: list[int]) -> int:
        if not items:
            return 0
        top = 0
        for i in range(len(items)):
            balloon = items[i]
            left = items[i - 1] if i > 0 else 1
            right = items[i + 1] if i + 1 < len(items) else 1
            burst = left * balloon * right
            rest = items[:i] + items[i + 1:]
            after = solve(rest)
            total = burst + after
            top = max(top, total)
        return top

    return solve(list(nums))
