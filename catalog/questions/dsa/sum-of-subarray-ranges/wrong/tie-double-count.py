def sub_array_ranges(nums):
    # Wrong on purpose: each scan passes over equal values, so two equal values both claim the pieces they share.
    largest = sum_of_largest(nums)
    negated = [-x for x in nums]
    return largest + sum_of_largest(negated)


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
    total = 0
    for i in range(n):
        value = values[i]
        pieces = left[i] * right[i]
        added = value * pieces
        total += added
    return total
