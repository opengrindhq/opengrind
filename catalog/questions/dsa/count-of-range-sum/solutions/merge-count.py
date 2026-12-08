from bisect import bisect_left, bisect_right


def count_range_sum(nums: list[int], lower: int, upper: int) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)

    def sort_and_count(values: list[int]) -> tuple[list[int], int]:
        if len(values) <= 1:
            return values, 0
        mid = len(values) // 2
        left, left_count = sort_and_count(values[:mid])
        right, right_count = sort_and_count(values[mid:])
        cross = 0
        for r in right:
            # An earlier total p makes a stretch in range when lower <= r - p <= upper.
            cross += bisect_right(left, r - lower) - bisect_left(left, r - upper)
        return sorted(left + right), left_count + right_count + cross

    return sort_and_count(prefix)[1]
