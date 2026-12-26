def has_pythagorean_triplet(nums: list[int]) -> bool:
    squares = sorted(x * x for x in nums)
    n = len(squares)
    for k in range(n - 1, 1, -1):
        target = squares[k]
        i, j = 0, k - 1
        while i < j:
            low, high = squares[i], squares[j]
            total = low + high
            if total == target:
                return True
            if total < target:
                i += 1
            else:
                j -= 1
    return False
