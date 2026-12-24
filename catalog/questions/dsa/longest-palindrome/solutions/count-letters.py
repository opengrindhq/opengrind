def longest_palindrome(s: str) -> int:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    total = 0
    has_odd = False
    for letter, count in counts.items():
        spare = count % 2  # 1 when one copy is left without a partner
        used = count - spare
        total += used
        if spare == 1:
            has_odd = True
    return total + 1 if has_odd else total
