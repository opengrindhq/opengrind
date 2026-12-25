def check_arithmetic_subarrays(nums: list[int], l: list[int], r: list[int]) -> list[bool]:
    # Wrong on purpose: checks the gaps in the order the values appear, without rearranging them.
    answer = []
    for lo, hi in zip(l, r):
        part = nums[lo:hi + 1]
        first = part[1] - part[0]
        ok = True
        for i in range(len(part) - 1):
            left, right = part[i], part[i + 1]
            gap = right - left
            if gap != first:
                ok = False
                break
        answer.append(ok)
    return answer
