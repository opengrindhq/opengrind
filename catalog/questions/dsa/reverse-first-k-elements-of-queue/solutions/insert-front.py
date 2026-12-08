def reverse_first_k(queue: list[int], k: int) -> list[int]:
    out = []
    for i in range(k):
        out.insert(0, queue[i])
    out.extend(queue[k:])
    return out
