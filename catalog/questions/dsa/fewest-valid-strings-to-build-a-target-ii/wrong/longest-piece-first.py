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
        last = i + step - 1  # the last letter this piece covers
        i = last + 1
        count += 1
    return count
