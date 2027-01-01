def digit_sum(s: str, k: int) -> str:
    while len(s) > k:
        joined = []
        for start in range(0, len(s), k):
            chunk = s[start:start + k]
            total = 0
            for digit in chunk:
                total += int(digit)
            joined.append(str(total))
        s = "".join(joined)
    return s
