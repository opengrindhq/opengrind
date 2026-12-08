def count_matches(s: str, u: str) -> int:
    # Wrong on purpose: any two letters may be swapped, not only neighbouring ones.
    m = len(u)
    count = 0
    for i in range(len(s) - m + 1):
        w = s[i:i + m]
        diff = [j for j in range(m) if w[j] != u[j]]
        if not diff or (len(diff) == 2 and w[diff[0]] == u[diff[1]] and w[diff[1]] == u[diff[0]]):
            count += 1
    return count
