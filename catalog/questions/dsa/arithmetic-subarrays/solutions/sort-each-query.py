def check_arithmetic_subarrays(nums: list[int], l: list[int], r: list[int]) -> list[bool]:
    answer = []
    for lo, hi in zip(l, r):
        part = sorted(nums[lo:hi + 1])
        gap = part[1] - part[0]
        answer.append(all(part[i + 1] - part[i] == gap for i in range(len(part) - 1)))
    return answer
