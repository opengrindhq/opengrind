def max_nearest_smaller_diff(arr: list[int]) -> int:
    # Wrong on purpose: pops only strictly larger values, so an equal value counts as smaller.
    n = len(arr)
    left = [0] * n
    right = [0] * n
    stack = []
    for i in range(n):
        while stack and arr[stack[-1]] > arr[i]:
            stack.pop()
        if stack:
            left[i] = arr[stack[-1]]
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and arr[stack[-1]] > arr[i]:
            stack.pop()
        if stack:
            right[i] = arr[stack[-1]]
        stack.append(i)
    return max(abs(left[i] - right[i]) for i in range(n))
