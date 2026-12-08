def sub_array_ranges(nums):
    # The total is the sum of every piece's largest value minus the sum of every piece's smallest.
    # The smallest values are the largest values of the negated list, with the sign flipped.
    return sum_of_largest(nums) + sum_of_largest([-x for x in nums])


def sum_of_largest(values):
    n = len(values)
    left = [0] * n  # how many starts, ending at i, keep values[i] as the largest
    right = [0] * n  # how many ends, starting at i, keep values[i] as the largest
    stack = []
    for i in range(n):
        while stack and values[stack[-1]] < values[i]:
            stack.pop()
        left[i] = i - (stack[-1] if stack else -1)
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        # Ties go to the leftmost copy, so each piece is counted once.
        while stack and values[stack[-1]] <= values[i]:
            stack.pop()
        right[i] = (stack[-1] if stack else n) - i
        stack.append(i)
    return sum(values[i] * left[i] * right[i] for i in range(n))
