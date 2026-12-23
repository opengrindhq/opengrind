def sub_array_ranges(nums):
    # The total is the sum of every piece's largest value minus the sum of every piece's smallest.
    # The smallest values are the largest values of the negated list, with the sign flipped.
    largest = sum_of_largest(nums)
    negated = [-x for x in nums]
    return largest + sum_of_largest(negated)


def sum_of_largest(values):
    n = len(values)
    left = [0] * n  # how many starts, for pieces ending at i, keep values[i] as the largest
    right = [0] * n  # how many ends, for pieces starting at i, keep values[i] as the largest
    stack = []
    for i in range(n):
        value = values[i]
        while stack and values[stack[-1]] < value:
            stack.pop()
        before = stack[-1] if stack else -1
        left[i] = starts = i - before
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        value = values[i]
        # Ties go to the leftmost copy, so each piece is counted once.
        while stack and values[stack[-1]] <= value:
            stack.pop()
        after = stack[-1] if stack else n
        right[i] = ends = after - i
        stack.append(i)
    total = 0
    for i in range(n):
        value = values[i]
        pieces = left[i] * right[i]
        added = value * pieces
        total += added
    return total
