def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    # Maps a running total to the first position where it appears; position k means the first k values.
    first_seen = {0: 0}
    total = 0
    for end, value in enumerate(nums):
        total += value
        # Look up before storing this total, so the run found is never empty.
        if total - target in first_seen:
            return [first_seen[total - target], end]
        first_seen.setdefault(total, end + 1)
    return [-1, -1]
