def smallest_palindrome(s: str) -> str:
    # Wrong on purpose: rounds each half-count up, so the odd middle letter is counted twice.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    left = ''.join(ch * ((counts[ch] + 1) // 2) for ch in sorted(counts))
    return left + left[::-1]
