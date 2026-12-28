def max_value_after_reverse(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for i in range(n - 1):
        total += abs(nums[i] - nums[i + 1])

    # A piece that touches an end of the list changes one gap, the one at the cut.
    end_gain = 0
    for cut in range(n - 1):
        before = nums[cut]
        after = nums[cut + 1]
        old_gap = abs(before - after)
        # Reverse the front: nums[0] lands beside after.
        front_gap = abs(nums[0] - after)
        front_gain = front_gap - old_gap
        # Reverse the back: nums[n - 1] lands beside before.
        back_gap = abs(before - nums[n - 1])
        back_gain = back_gap - old_gap
        end_gain = max(end_gain, front_gain, back_gain)

    # A piece in the middle changes two gaps. Each gap is a bar on the number line.
    earliest_end = float("inf")
    latest_start = float("-inf")
    for pair in range(n - 1):
        start = min(nums[pair], nums[pair + 1])
        end = max(nums[pair], nums[pair + 1])
        earliest_end = min(earliest_end, end)
        latest_start = max(latest_start, start)

    # Both new gaps cross the space between the two bars. Below zero, the bars overlap.
    space = latest_start - earliest_end
    middle_gain = 2 * space
    return total + max(end_gain, middle_gain)
