def find_valid_pair(s: str) -> str:
    counts = [0] * 10  # counts[d] is how many times the digit d is in s
    for c in s:
        digit = int(c)
        counts[digit] += 1
    for i in range(len(s) - 1):
        pair = s[i:i + 2]
        a, b = int(pair[0]), int(pair[1])
        if a != b and counts[a] == a and counts[b] == b:
            return pair
    return ""
