def largest_variance(s: str) -> int:
    best = 0
    for start in range(len(s)):
        counts = [0] * 26
        for end in range(start, len(s)):
            counts[ord(s[end]) - ord("a")] += 1
            present = [k for k in counts if k > 0]
            # The largest gap between two letters that occur is the most of one minus the least of another.
            most = max(present)
            least = min(present)
            gap = most - least
            best = max(best, gap)
    return best
