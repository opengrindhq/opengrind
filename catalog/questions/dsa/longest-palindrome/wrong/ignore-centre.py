def longest_palindrome(s: str) -> int:
    # Wrong on purpose: pairs are counted, but a letter left over for the centre is never added.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    return sum(count - count % 2 for count in counts.values())
