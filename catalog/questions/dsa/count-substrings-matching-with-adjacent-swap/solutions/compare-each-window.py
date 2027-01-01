def count_matches(s: str, u: str) -> int:
    n, m = len(s), len(u)
    count = 0
    for start in range(n - m + 1):
        # The first place where the window and u differ.
        p = 0
        while p < m and s[start + p] == u[p]:
            p += 1

        # Only a swap of that letter with the next one can repair it. The rest must already agree.
        end = p
        if p + 1 < m and s[start + p] == u[p + 1] and s[start + p + 1] == u[p]:
            end = p + 2
            while end < m and s[start + end] == u[end]:
                end += 1

        if end == m:
            count += 1
    return count
