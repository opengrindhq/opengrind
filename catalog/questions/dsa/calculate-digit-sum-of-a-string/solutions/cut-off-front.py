def digit_sum(s: str, k: int) -> str:
    while len(s) > k:
        joined = []
        rest = s
        while len(rest) > 0:
            chunk = rest[:k]
            rest = rest[k:]
            total = 0
            for digit in chunk:
                total += int(digit)
            joined.append(str(total))
        s = "".join(joined)
    return s
