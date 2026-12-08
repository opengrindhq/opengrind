def is_array_special(nums: list[int], queries: list[list[int]]) -> list[bool]:
    # bad_so_far[i] counts the neighbouring pairs, up to index i, whose two numbers share a parity.
    bad_so_far = [0] * len(nums)
    for i in range(1, len(nums)):
        same_parity = (nums[i] - nums[i - 1]) % 2 == 0
        bad_so_far[i] = bad_so_far[i - 1] + (1 if same_parity else 0)
    # A range adds no new bad pair exactly when both of its ends carry the same running count.
    return [bad_so_far[right] == bad_so_far[left] for left, right in queries]
