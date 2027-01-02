def min_valid_strings(words: list[str], target: str) -> int:
    n = len(target)
    # best[j]: fewest pieces that spell the first j letters of the target, or -1.
    best = [-1] * (n + 1)
    best[0] = 0
    for i in range(n):
        reach = 0  # the longest valid piece that starts at position i
        if best[i] >= 0:
            for word in words:
                size = 0
                while size < len(word) and i + size < n and word[size] == target[i + size]:
                    size += 1
                reach = max(reach, size)
        end = i + reach
        count = best[i] + 1
        # Every shorter piece from i is valid too, so a piece can end at any of these positions.
        for j in range(i + 1, end + 1):
            if best[j] < 0 or count < best[j]:
                best[j] = count
    return best[n]
