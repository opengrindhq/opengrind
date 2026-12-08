def reverse_first_k(queue: list[int], k: int) -> list[int]:
    stack = []
    for i in range(k):
        stack.append(queue[i])
    out = []
    while stack:
        out.append(stack.pop())
    out.extend(queue[k:])
    return out
