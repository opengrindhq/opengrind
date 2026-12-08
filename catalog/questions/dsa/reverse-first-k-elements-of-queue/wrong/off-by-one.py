def reverse_first_k(queue: list[int], k: int) -> list[int]:
    # Wrong on purpose: reverses only the first K minus one elements.
    head = queue[:max(k - 1, 0)]
    return head[::-1] + queue[len(head):]
