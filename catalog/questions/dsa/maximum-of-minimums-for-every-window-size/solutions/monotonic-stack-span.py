def max_of_mins(arr: list[int]) -> list[int]:
    n = len(arr)
    NONE = -10**18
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
        span = right[i] - left[i] - 1
        best[span] = max(best[span], arr[i])
    for k in range(n - 1, 0, -1):
        best[k] = max(best[k], best[k + 1])
    return best[1:n + 1]
