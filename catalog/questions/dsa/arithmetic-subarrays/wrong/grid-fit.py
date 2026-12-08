def check_arithmetic_subarrays(nums: list[int], l: list[int], r: list[int]) -> list[bool]:
    # Wrong on purpose: every value must sit on the grid the ends imply, but repeats and gaps are not checked.
    answer = []
    for lo_i, hi_i in zip(l, r):
        part = nums[lo_i:hi_i + 1]
        low, high = min(part), max(part)
        steps = len(part) - 1
        if low == high:
            answer.append(True)
        elif (high - low) % steps != 0:
            answer.append(False)
        else:
            step = (high - low) // steps
            answer.append(all((x - low) % step == 0 for x in part))
    return answer
