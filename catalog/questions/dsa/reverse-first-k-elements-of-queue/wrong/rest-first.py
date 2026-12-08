def reverse_first_k(queue: list[int], k: int) -> list[int]:
    # Wrong on purpose: moves the remaining elements to the front, then the reversed group.
    return queue[k:] + queue[:k][::-1]
