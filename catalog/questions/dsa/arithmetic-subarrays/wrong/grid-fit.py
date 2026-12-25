def check_arithmetic_subarrays(nums: list[int], l: list[int], r: list[int]) -> list[bool]:
    # Wrong on purpose: every value must land on an even spot between the ends, but nothing checks that every spot is filled.
    answer = []
    for lo, hi in zip(l, r):
        part = nums[lo:hi + 1]
        low, high = min(part), max(part)
        gaps = len(part) - 1
        if low == high:
            answer.append(True)
        elif (high - low) % gaps != 0:
            answer.append(False)
        else:
            gap = (high - low) // gaps
            spots = [low + gap * k for k in range(gaps + 1)]  # the spots, listed for the picture only
            ok = True
            for i in range(len(part)):
                value = part[i]
                spot = (value - low) // gap  # which spot it lands on, counted from low
                if (value - low) % gap != 0:
                    ok = False
                    break
            answer.append(ok)
    return answer
