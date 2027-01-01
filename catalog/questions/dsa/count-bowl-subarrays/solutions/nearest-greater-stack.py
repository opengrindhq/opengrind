def find_nearest_taller(nums: list[int], left: list[int], right: list[int]) -> None:
    stack = []  # walls still waiting for a taller wall on their right; the shortest is on top
    for i, x in enumerate(nums):
        while stack and nums[stack[-1]] < x:
            wall = stack.pop()
            right[wall] = i
        before = stack[-1] if stack else -1
        stack.append(i)
        left[i] = before


def count_bowl_subarrays(nums: list[int]) -> int:
    n = len(nums)
    prev_taller = [-1] * n  # -1: no taller wall on the left
    next_taller = [n] * n  # n: no taller wall on the right
    find_nearest_taller(nums, prev_taller, next_taller)
    count = 0
    for m in range(n):
        before = prev_taller[m]
        after = next_taller[m]
        if before >= 0 and after < n:
            count += 1
    return count
