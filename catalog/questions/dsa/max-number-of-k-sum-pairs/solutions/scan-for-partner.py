def max_operations(nums: list[int], k: int) -> int:
    remaining = list(nums)
    operations = 0
    found = True
    while found:
        found = False
        for i in range(len(remaining)):
            first = remaining[i]
            for j in range(i + 1, len(remaining)):
                second = remaining[j]
                if first + second == k:
                    # Remove the later index first, so the earlier one keeps its place.
                    del remaining[j]
                    del remaining[i]
                    operations += 1
                    found = True
                    break
            if found:
                break
    return operations
