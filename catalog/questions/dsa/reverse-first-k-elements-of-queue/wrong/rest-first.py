from collections import deque


def reverse_first_k(queue: list[int], k: int) -> list[int]:
    # Wrong on purpose: adds the reversed group behind the rest and stops, so the rest stays at the front.
    queue = deque(queue)
    stack = []
    for _ in range(k):
        stack.append(queue.popleft())
    while stack:
        queue.append(stack.pop())
    return list(queue)
