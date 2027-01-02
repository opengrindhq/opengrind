from collections import deque


def max_equal_length(a: list[int], x: int) -> int:
    maxes = deque()  # positions whose values fall from front to back
    left = 0
    total = 0
    best = 0
    for right, value in enumerate(a):
        total += value
        while maxes and a[maxes[-1]] <= value:
            maxes.pop()  # no larger than value, and it leaves sooner
        maxes.append(right)
        size = right - left + 1
        high = a[maxes[0]]
        # Raising every element in the window to its largest costs this much.
        cost = size * high - total
        while cost > x:
            total -= a[left]
            if maxes[0] == left:
                maxes.popleft()
            left += 1
            size -= 1
            high = a[maxes[0]]
            cost = size * high - total
        best = max(best, size)
    return best
