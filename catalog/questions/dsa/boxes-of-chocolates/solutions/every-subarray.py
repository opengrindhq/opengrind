def max_equal_share(boxes: list[int], k: int) -> int:
    best = -1
    n = len(boxes)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += boxes[end]
            if total % k == 0 and total > best:
                best = total
    return best // k if best >= 0 else -1
