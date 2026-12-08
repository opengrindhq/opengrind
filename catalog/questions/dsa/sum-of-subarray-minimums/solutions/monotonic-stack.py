def sum_subarray_mins(arr: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(arr)
    # left[i]: how many starts can pair with i, up to the nearest strictly smaller value on the left.
    # right[i]: how many ends can pair with i, up to the nearest smaller-or-equal value on the right.
    # The tie rule gives each piece exactly one owner: its rightmost smallest value.
    left = [0] * n
    right = [0] * n
    stack: list[int] = []
    for i in range(n):
        while stack and arr[stack[-1]] >= arr[i]:
            stack.pop()
        left[i] = i - (stack[-1] if stack else -1)
        stack.append(i)
    stack = []
    for i in range(n - 1, -1, -1):
        while stack and arr[stack[-1]] > arr[i]:
            stack.pop()
        right[i] = (stack[-1] if stack else n) - i
        stack.append(i)
    return sum(arr[i] * left[i] * right[i] for i in range(n)) % MOD
