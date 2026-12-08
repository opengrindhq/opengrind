def max_coins(nums: list[int]) -> int:
    def best(items: list[int]) -> int:
        if not items:
            return 0
        top = 0
        for i in range(len(items)):
            left = items[i - 1] if i > 0 else 1
            right = items[i + 1] if i + 1 < len(items) else 1
            rest = items[:i] + items[i + 1:]
            top = max(top, left * items[i] * right + best(rest))
        return top

    return best(list(nums))
