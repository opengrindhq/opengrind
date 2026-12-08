def max_coins(nums: list[int]) -> int:
    # Wrong on purpose: always bursts whichever balloon pays the most right now.
    items = list(nums)
    total = 0
    while items:
        pick, pay = 0, -1
        for i in range(len(items)):
            left = items[i - 1] if i > 0 else 1
            right = items[i + 1] if i + 1 < len(items) else 1
            if left * items[i] * right > pay:
                pick, pay = i, left * items[i] * right
        total += pay
        del items[pick]
    return total
