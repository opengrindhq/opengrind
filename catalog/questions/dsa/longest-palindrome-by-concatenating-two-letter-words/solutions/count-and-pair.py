def longest_palindrome(words: list[str]) -> int:
    counts = {}
    for w in words:
        counts[w] = counts.get(w, 0) + 1
    total = 0
    has_middle = False
    for word, copies in counts.items():
        reverse = word[::-1]
        reverse_copies = counts.get(reverse, 0)
        pairs = 0
        spare = 0  # 1 when a copy is left that could stand in the middle
        if word == reverse:
            pairs = copies // 2
            spare = copies % 2
        elif word < reverse:  # count each pair at one of its two words only
            pairs = min(copies, reverse_copies)
        total += pairs * 4
        if spare == 1:
            has_middle = True
    return total + (2 if has_middle else 0)
