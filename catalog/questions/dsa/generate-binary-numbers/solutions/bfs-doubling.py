from collections import deque


def generate_binary_numbers(n: int) -> list[str]:
    result = []
    queue = deque([1])
    while queue:
        x = queue.popleft()
        if x > n:
            break
        result.append(bin(x)[2:])
        queue.append(2 * x)
        queue.append(2 * x + 1)
    return result
