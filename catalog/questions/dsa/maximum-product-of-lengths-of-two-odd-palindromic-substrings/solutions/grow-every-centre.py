def max_product(s: str) -> int:
    n = len(s)
    # ends[i], starts[i]: the longest odd palindrome that ends, or starts, at place i. A single letter always does.
    ends = [1] * n
    starts = [1] * n
    for center in range(n):
        radius = 0
        while center - radius - 1 >= 0 and center + radius + 1 < n and s[center - radius - 1] == s[center + radius + 1]:
            radius += 1
            length = 2 * radius + 1
            ends[center + radius] = max(ends[center + radius], length)
            starts[center - radius] = max(starts[center - radius], length)
        first, last = center - radius, center + radius

    # left[i]: the longest inside s[0..i]. right[i]: the longest inside s[i..n-1].
    left = ends[:]
    for i in range(1, n):
        left[i] = max(left[i - 1], ends[i])
    right = starts[:]
    for i in range(n - 2, -1, -1):
        right[i] = max(right[i + 1], starts[i])

    best = 0
    for cut in range(n - 1):
        # The first piece stays in s[0..cut], the second in s[cut+1..n-1].
        before, after = left[cut], right[cut + 1]
        product = before * after
        best = max(best, product)
    return best
