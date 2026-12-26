def number_of_arrays(s: str, k: int) -> int:
    MOD = 10**9 + 7
    n = len(s)
    ways = [0] * (n + 1)  # ways[i]: how many lists print the first i digits
    ways[0] = 1
    for end in range(1, n + 1):
        total = 0
        for start in range(end):
            if s[start] == "0" or end - start > len(str(k)):
                continue
            piece = int(s[start:end])  # the last number of the list
            if piece <= k:
                total = (total + ways[start]) % MOD
        ways[end] = total
    return ways[n]
