def largest_variance(s: str) -> int:
    best = 0
    for i in range(len(s)):
        counts = [0] * 26
        for j in range(i, len(s)):
            counts[ord(s[j]) - ord("a")] += 1
            present = [k for k in counts if k > 0]
            # The largest gap between two letters that occur is the most of one minus the least of another.
            best = max(best, max(present) - min(present))
    return best
