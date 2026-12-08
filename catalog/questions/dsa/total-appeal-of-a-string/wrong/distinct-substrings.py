def appeal_sum(s: str) -> int:
    # Wrong on purpose: each distinct substring is counted once, however many places it appears.
    total = 0
    seen = set()
    for start in range(len(s)):
        for end in range(start + 1, len(s) + 1):
            piece = s[start:end]
            if piece not in seen:
                seen.add(piece)
                total += len(set(piece))
    return total
