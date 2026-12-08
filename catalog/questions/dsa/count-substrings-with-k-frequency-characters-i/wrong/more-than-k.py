def number_of_substrings(s, k):
    n = len(s)
    counts = [0] * 26
    right = 0
    total = 0
    for left in range(n):
        while right < n and max(counts) <= k:
            counts[ord(s[right]) - ord("a")] += 1
            right += 1
        if max(counts) > k:
            total += n - right + 1
        counts[ord(s[left]) - ord("a")] -= 1
    return total
