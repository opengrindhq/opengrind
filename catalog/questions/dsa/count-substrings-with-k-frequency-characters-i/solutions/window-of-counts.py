def number_of_substrings(s: str, k: int) -> int:
    n = len(s)
    # counts holds the copies of each letter in the window, s[left] up to s[right - 1].
    counts = [0] * 26
    right = 0
    total = 0
    for left in range(n):
        most = max(counts)
        while right < n and most < k:
            counts[ord(s[right]) - ord("a")] += 1
            right += 1
            most = max(counts)
        if most >= k:
            # first_end is the first end that works, so every end from there on works too.
            first_end = right - 1
            ends = n - first_end
            total += ends
        counts[ord(s[left]) - ord("a")] -= 1
    return total
