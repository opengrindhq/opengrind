def maximum_sum(arr: list[int]) -> int:
    n = len(arr)
    best = None
    for left in range(n):
        for right in range(left, n):
            total = sum(arr[i] for i in range(left, right + 1))
            most = total  # the most this part can leave, with or without a deletion
            gone = -1  # the place of the value deleted to get there, or -1 for none
            if right > left:
                # Delete each value in turn; two or more values leave at least one behind.
                for drop in range(left, right + 1):
                    if total - arr[drop] > most:
                        most = total - arr[drop]
                        gone = drop
            if best is None or most > best:
                best = most
    return best
