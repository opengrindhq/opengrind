from collections import deque


def jumping_numbers(n: int) -> list[int]:
    result = []
    queue = deque(range(10))
    while queue:
        x = queue.popleft()
        if x > n:
            break
        result.append(x)
        if x == 0:
            continue
        last = x % 10
        for d in (last - 1, last + 1):
            child = x * 10 + d
            if 0 <= d <= 9 and child <= n:
                queue.append(child)
    return result
