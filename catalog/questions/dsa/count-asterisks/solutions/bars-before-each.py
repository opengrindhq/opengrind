def count_asterisks(s: str) -> int:
    count = 0
    for i in range(len(s)):
        ch = s[i]
        if ch == "*":
            bars = 0
            for j in range(i):
                if s[j] == "|":
                    bars += 1
            # An even number of bars means every pair that opened has closed.
            if bars % 2 == 0:
                count += 1
    return count
