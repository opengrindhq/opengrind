def sub_array_ranges(nums):
    # Wrong on purpose: a value equal to another on its left still counts as leading the piece, so tied pieces are counted twice.
    return sum_of_largest(nums) + sum_of_largest([-x for x in nums])


def sum_of_largest(values):
    n = len(values)
    left = [0] * n
    right = [0] * n
    stack = []
    for i in range(n):
        while stack and values[stack[-1]] <= values[i]:
            stack.pop()
        left[i] = i - (stack[-1] if stack else -1)
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and values[stack[-1]] <= values[i]:
            stack.pop()
        right[i] = (stack[-1] if stack else n) - i
        stack.append(i)
    return sum(values[i] * left[i] * right[i] for i in range(n))
