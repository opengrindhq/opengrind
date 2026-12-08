def min_valid_strings(words: list[str], target: str) -> int:
    # Wrong on purpose: always takes the longest valid piece from the current position, and never backs up.
    prefixes = {word[:k] for word in words for k in range(1, len(word) + 1)}
    n = len(target)
    count, i = 0, 0
    while i < n:
        step = 0
        for k in range(1, n - i + 1):
            if target[i:i + k] not in prefixes:
                break
            step = k
        if step == 0:
            return -1
        i += step
        count += 1
    return count
