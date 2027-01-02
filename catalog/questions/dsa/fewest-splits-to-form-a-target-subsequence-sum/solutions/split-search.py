def min_operations(nums: list[int], target: int) -> int:
    if sum(nums) < target:
        return -1
    first = sorted(nums, reverse=True)
    lists, used = [first], [0]  # every list reached, and how many splits each one took
    seen = {tuple(first)}
    at = 0
    while at < len(lists):
        numbers, splits = lists[at], used[at]
        # Biggest first, take whatever fits. With powers of two this finds the sum if there is one.
        taken, short = [], target
        for v in numbers:
            if v <= short:
                taken.append(v)
                short -= v
        if short == 0:
            return splits
        for i, v in enumerate(numbers):
            if v > 1 and (i + 1 == len(numbers) or numbers[i + 1] != v):
                # Halving the last copy of a size keeps the list in order.
                after = numbers[:i] + [v // 2, v // 2] + numbers[i + 1:]
                if tuple(after) not in seen:
                    seen.add(tuple(after))
                    lists.append(after)
                    used.append(splits + 1)
        at += 1
    return -1
