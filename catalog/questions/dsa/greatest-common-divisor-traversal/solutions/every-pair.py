from math import gcd


def can_traverse_all_pairs(nums):
    n = len(nums)
    reached = [False] * n
    reached[0] = True
    stack = [0]
    while stack:
        i = stack.pop()
        for j in range(n):
            if not reached[j]:
                shared = gcd(nums[i], nums[j])
                if shared > 1:
                    reached[j] = True
                    stack.append(j)
    return all(reached)
