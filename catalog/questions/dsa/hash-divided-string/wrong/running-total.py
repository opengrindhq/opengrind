def string_hash(s: str, k: int) -> str:
    # Wrong on purpose: the running total is never reset, so each block carries over the sums of the blocks before.
    total = 0
    result = []
    for start in range(0, len(s), k):
        for ch in s[start:start + k]:
            total += ord(ch) - ord("a")
        result.append(chr(ord("a") + total % 26))
    return "".join(result)
