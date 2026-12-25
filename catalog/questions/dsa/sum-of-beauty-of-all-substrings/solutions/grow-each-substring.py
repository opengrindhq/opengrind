def beauty_sum(s: str) -> int:
    total = 0
    n = len(s)
    for start in range(n):
        counts = [0] * 26
        for end in range(start, n):
            letter = s[end]
            counts[ord(letter) - ord("a")] += 1
            present = [c for c in counts if c]  # letters not in the substring don't count
            most, least = max(present), min(present)
            beauty = most - least
            total += beauty
    return total
