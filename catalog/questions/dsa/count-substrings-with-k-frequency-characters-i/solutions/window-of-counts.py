def number_of_substrings(s, k):
    n = len(s)
    # counts[c] is how often letter c appears in the window [left, right).
    counts = [0] * 26
    right = 0
    total = 0
    for left in range(n):
        while right < n and max(counts) < k:
            counts[ord(s[right]) - ord("a")] += 1
            right += 1
        if max(counts) >= k:
            # The window [left, right - 1] qualifies, so every substring from left ending at or after it does too.
            total += n - right + 1
        counts[ord(s[left]) - ord("a")] -= 1
    return total
