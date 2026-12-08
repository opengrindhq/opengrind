def earliest_second_to_mark_indices(nums: list[int], change_indices: list[int]) -> int:
    n, m = len(nums), len(change_indices)

    def feasible(limit: int) -> bool:
        # Each position is marked at its last listing up to `limit`, the latest mark it can have.
        last = {}
        for second in range(1, limit + 1):
            last[change_indices[second - 1]] = second
        if len(last) < n:
            return False
        total = 0
        marks = sorted(last.items(), key=lambda item: item[1])
        for done, (position, mark_second) in enumerate(marks):
            total += nums[position - 1]
            # Seconds before this mark that are not marks themselves: mark_second - 1 - done.
            if total > mark_second - 1 - done:
                return False
        return True

    if not feasible(m):
        return -1
    low, high = 1, m
    while low < high:
        middle = (low + high) // 2
        if feasible(middle):
            high = middle
        else:
            low = middle + 1
    return low
