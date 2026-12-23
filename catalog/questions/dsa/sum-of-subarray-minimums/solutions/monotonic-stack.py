def sum_subarray_mins(arr: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr)
    # left[i]: how many starts arr[i] can pair with, back to the nearest strictly smaller value.
    # right[i]: how many ends it can pair with, on to the nearest smaller-or-equal value.
    # The tie rule gives each piece exactly one owner: its rightmost smallest value.
    left = [0] * n
    right = [0] * n
    stack: list[int] = []
    for i in range(n):
        while stack and arr[stack[-1]] >= arr[i]:
            stack.pop()
        before = stack[-1] if stack else -1
        stack.append(i)
        starts = i - before
        left[i] = starts
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and arr[stack[-1]] > arr[i]:
            stack.pop()
        after = stack[-1] if stack else n
        stack.append(i)
        ends = after - i
        right[i] = ends
    total = 0
    for k in range(n):
        pieces = left[k] * right[k]  # any of its starts with any of its ends
        added = arr[k] * pieces
        total += added
    return total % MOD
