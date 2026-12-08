from collections import deque


def max_equal_length(a: list[int], x: int) -> int:
    best = 0
    left = 0
    total = 0
    maxes = deque()  # indices whose values decrease from front to back
    for right, value in enumerate(a):
        total += value
        while maxes and a[maxes[-1]] <= value:
            maxes.pop()
        maxes.append(right)
        # Raising every element in the window to its largest costs this much.
        while (right - left + 1) * a[maxes[0]] - total > x:
            total -= a[left]
            if maxes[0] == left:
                maxes.popleft()
            left += 1
        best = max(best, right - left + 1)
    return best
