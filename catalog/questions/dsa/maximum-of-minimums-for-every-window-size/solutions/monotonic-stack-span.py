def max_of_mins(arr: list[int]) -> list[int]:
    n = len(arr)
    NONE = float("-inf")
    left = [-1] * n
    right = [n] * n
    stack = []
    for i in range(n):
        while stack and arr[stack[-1]] >= arr[i]:
            right[stack.pop()] = i
        left[i] = stack[-1] if stack else -1
        stack.append(i)
    best = [NONE] * (n + 2)
    for i in range(n):
        first = left[i] + 1
        last = right[i] - 1
        span = last - first + 1
        best[span] = max(best[span], arr[i])
    for k in range(n - 1, 0, -1):
        longer = best[k + 1]
        best[k] = max(best[k], longer)
    return best[1:n + 1]
