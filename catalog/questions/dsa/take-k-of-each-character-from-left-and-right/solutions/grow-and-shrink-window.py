def take_characters(s: str, k: int) -> int:
    n = len(s)
    total = [0, 0, 0]
    for ch in s:
        total[ord(ch) - 97] += 1
    if any(total[c] < k for c in range(3)):
        return -1
    allowed = [total[c] - k for c in range(3)]
    counts = [0, 0, 0]
    left = 0
    widest = 0
    for right in range(n):
        i = ord(s[right]) - 97
        counts[i] += 1
        # The untaken middle may not hold more than total - k of any letter.
        while counts[i] > allowed[i]:
            counts[ord(s[left]) - 97] -= 1
            left += 1
        widest = max(widest, right - left + 1)
    return n - widest
