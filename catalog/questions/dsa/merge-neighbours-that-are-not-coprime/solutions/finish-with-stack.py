from math import gcd


def merge_neighbours(nums: list[int]) -> list[int]:
    stack = []
    for value in nums:
        while stack and gcd(stack[-1], value) > 1:
            top = stack.pop()
            value = top // gcd(top, value) * value
        stack.append(value)
    return stack
