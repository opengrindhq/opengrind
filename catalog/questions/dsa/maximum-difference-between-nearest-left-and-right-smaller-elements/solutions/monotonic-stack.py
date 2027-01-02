def smaller_on_left(arr: list[int]) -> list[int]:
    left = [0] * len(arr)
    stack = []  # positions whose values rise from bottom to top
    for i in range(len(arr)):
        value = arr[i]
        while stack and arr[stack[-1]] >= value:
            stack.pop()
        if stack:
            left[i] = arr[stack[-1]]
        stack.append(i)
    return left


def smaller_on_right(arr: list[int]) -> list[int]:
    right = [0] * len(arr)
    stack = []
    for i in range(len(arr) - 1, -1, -1):
        value = arr[i]
        while stack and arr[stack[-1]] >= value:
            stack.pop()
        if stack:
            right[i] = arr[stack[-1]]
        stack.append(i)
    return right


def max_nearest_smaller_diff(arr: list[int]) -> int:
    left = smaller_on_left(arr)
    right = smaller_on_right(arr)
    best = 0
    for i in range(len(arr)):
        difference = abs(left[i] - right[i])
        best = max(best, difference)
    return best
