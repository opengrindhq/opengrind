def earliest_second_to_mark_indices(nums: list[int], change_indices: list[int]) -> int:
    n, m = len(nums), len(change_indices)

    def feasible(limit: int) -> bool:
        last = {}
        for second in range(1, limit + 1):
            last[change_indices[second - 1]] = second
        if len(last) < n:
            return False
        total = 0
        marks = sorted(last.items(), key=lambda item: item[1])
        for position, mark_second in marks:
            total += nums[position - 1]
            # Mistake: every second before the mark is counted as free, the earlier marks too.
            if total > mark_second - 1:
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
