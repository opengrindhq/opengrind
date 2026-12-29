from math import gcd


def merge_neighbours(nums: list[int]) -> list[int]:
    stack = []
    for num in nums:
        value = num
        while stack:
            top = stack[-1]
            shared = gcd(top, value)
            if shared == 1:
                break
            value = top // shared * value
            stack.pop()
        stack.append(value)
    return stack
