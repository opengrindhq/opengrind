def earliest_second_to_mark_indices(nums: list[int], change_indices: list[int]) -> int:
    n, m = len(nums), len(change_indices)

    def last_listings(limit: int) -> list[int]:
        # last[p] is the latest second up to limit that lists position p, or 0 if none does.
        last = [0] * (n + 1)
        for second in range(1, limit + 1):
            last[change_indices[second - 1]] = second
        return last

    def work_fits(last: list[int]) -> bool:
        if 0 in last[1:]:
            return False
        marks = sorted((last[p], p) for p in range(1, n + 1))
        total = 0
        for done, (mark_second, position) in enumerate(marks):
            need = nums[position - 1]
            total += need
            # The seconds before this mark, less the ones used by earlier marks.
            free = mark_second - 1 - done
            if total > free:
                return False
        return True

    if not work_fits(last_listings(m)):
        return -1
    low, high = 1, m
    while low < high:
        middle = (low + high) // 2
        last = last_listings(middle)
        fits = work_fits(last)
        if fits:
            high = middle
        else:
            low = middle + 1
    return low
