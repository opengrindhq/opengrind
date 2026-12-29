def max_value(nums: list[int], k: int) -> int:
    # Wrong on purpose: keeps only the largest OR for each count, and XORs the two largest.
    n = len(nums)

    def largest_or(seq: list[int]) -> list[int]:
        # out[i]: the largest OR of exactly k elements from seq[:i + 1], or -1 if there are none.
        best = [-1] * (k + 1)
        best[0] = 0
        out = []
        for x in seq:
            for c in range(k, 0, -1):
                if best[c - 1] >= 0:
                    best[c] = max(best[c], best[c - 1] | x)
            out.append(best[k])
        return out

    left = largest_or(nums)
    right = largest_or(nums[::-1])
    result = 0
    for p in range(n - 1):
        a, b = left[p], right[n - p - 2]  # the largest OR on each side of the cut
        if a >= 0 and b >= 0:
            value = a ^ b
            result = max(result, value)
    return result
