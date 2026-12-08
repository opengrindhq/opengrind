def num_decodings(s: str) -> int:
    n = len(s)

    def ways(i: int) -> int:
        if i == n:
            return 1
        if s[i] == "0":
            return 0
        total = ways(i + 1)
        if i + 1 < n and 10 <= int(s[i:i + 2]) <= 26:
            total += ways(i + 2)
        return total

    return ways(0)
