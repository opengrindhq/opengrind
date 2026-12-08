def max_of_mins(arr: list[int]) -> list[int]:
    # Wrong on purpose: each value is recorded only at its exact widest length, and the carry step is skipped.
    n = len(arr)
    left = [-1] * n
    right = [n] * n
    stack = []
    for i in range(n):
        while stack and arr[stack[-1]] >= arr[i]:
            right[stack.pop()] = i
        left[i] = stack[-1] if stack else -1
        stack.append(i)
    best = [-10**18] * (n + 2)
    for i in range(n):
        span = right[i] - left[i] - 1
        best[span] = max(best[span], arr[i])
    return best[1:n + 1]
