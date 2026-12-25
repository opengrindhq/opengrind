def take_characters(s: str, k: int) -> int:
    n = len(s)
    total = [s.count(ch) for ch in "abc"]
    if any(total[c] < k for c in range(3)):
        return -1
    allowed = [total[c] - k for c in range(3)]
    counts = [0, 0, 0]
    left = 0
    widest = 0
    for right in range(n):
        letter = s[right]
        i = ord(letter) - 97
        counts[i] += 1
        # The untaken middle may not hold more than total - k of any letter.
        while counts[i] > allowed[i]:
            dropped = s[left]
            counts[ord(dropped) - 97] -= 1
            left += 1
        length = right - left + 1
        widest = max(widest, length)
    return n - widest
