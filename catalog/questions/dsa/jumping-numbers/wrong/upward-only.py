from collections import deque


def jumping_numbers(n: int) -> list[int]:
    # Wrong on purpose: only ever adds the child whose new digit is one higher.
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
        if last < 9 and x * 10 + last + 1 <= n:
            queue.append(x * 10 + last + 1)
    return result
