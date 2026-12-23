def find_length_of_shortest_subarray(arr: list[int]) -> int:
    n = len(arr)
    best = n  # removing everything always works
    for left in range(n + 1):
        shortest = n  # the shortest block starting at left that works
        for right in range(left, n + 1):
            # Cut out arr[left:right] and check what is left.
            rest = arr[:left] + arr[right:]
            if all(rest[i] <= rest[i + 1] for i in range(len(rest) - 1)):
                shortest = min(shortest, right - left)
        best = min(best, shortest)
    return best
