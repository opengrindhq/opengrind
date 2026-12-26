def check_arithmetic_subarrays(nums: list[int], l: list[int], r: list[int]) -> list[bool]:
    answer = []
    for lo, hi in zip(l, r):
        part = sorted(nums[lo:hi + 1])  # a copy, so nums keeps its order for the next query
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
