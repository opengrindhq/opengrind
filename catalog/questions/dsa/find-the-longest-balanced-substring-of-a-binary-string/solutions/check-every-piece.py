def find_the_longest_balanced_substring(s: str) -> int:
    best = 0
    for start in range(len(s)):
        longest = 0  # the longest balanced piece from this start
        for end in range(start + 1, len(s), 2):
            length = end - start + 1
            half = length // 2
            piece = s[start:end + 1]
            if piece == "0" * half + "1" * half:
                longest = length
        best = max(best, longest)
    return best
