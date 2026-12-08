def generate_palindromes(s):
    # Wrong on purpose: never places the odd letter in the middle, so odd-length words come out too short.
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    if sum(1 for c in counts.values() if c % 2) > 1:
        return []
    half_counts = {ch: c // 2 for ch, c in counts.items()}
    half_len = sum(half_counts.values())
    result = []
    chosen = []

    def walk():
        if len(chosen) == half_len:
            left = "".join(chosen)
            result.append(left + left[::-1])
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
