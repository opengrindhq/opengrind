def maximum_sum(arr: list[int]) -> int:
    n = len(arr)
    best = None
    for left in range(n):
        for right in range(left, n):
            total = sum(arr[left:right + 1])
            if best is None or total > best:
                best = total
            if right > left:
                # Delete each value in turn; two or more values leave at least one behind.
                for drop in range(left, right + 1):
                    if total - arr[drop] > best:
                        best = total - arr[drop]
    return best
