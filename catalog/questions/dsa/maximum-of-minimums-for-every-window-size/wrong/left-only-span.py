def max_of_mins(arr: list[int]) -> list[int]:
    # Wrong on purpose: each value only looks left, so its window ends where it sits.
    n = len(arr)
    best = [-10**18] * (n + 2)
    stack = []
    for i in range(n):
        while stack and arr[stack[-1]] >= arr[i]:
            stack.pop()
        left = stack[-1] if stack else -1
        best[i - left] = max(best[i - left], arr[i])
        stack.append(i)
    for k in range(n - 1, 0, -1):
        best[k] = max(best[k], best[k + 1])
    return best[1:n + 1]
