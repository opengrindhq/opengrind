def generate_palindromes(s):
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    odd = [ch for ch, c in counts.items() if c % 2]
    if len(odd) > 1:
        return []
    middle = odd[0] if odd else ""
    half_counts = {ch: c // 2 for ch, c in counts.items()}
    half_len = len(s) // 2
    result = []
    chosen = []

    def walk():
        if len(chosen) == half_len:
            left = "".join(chosen)
            result.append(left + middle + left[::-1])
            return
        for ch in sorted(half_counts):
            if half_counts[ch]:
                half_counts[ch] -= 1
                chosen.append(ch)
                walk()
                chosen.pop()
                half_counts[ch] += 1

    walk()
    return result
