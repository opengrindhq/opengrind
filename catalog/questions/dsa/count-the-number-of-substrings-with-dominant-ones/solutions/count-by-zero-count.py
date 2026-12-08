def number_of_substrings(s: str) -> int:
    n = len(s)
    zeros_at = [i for i, c in enumerate(s) if c == "0"]
    m = len(zeros_at)
    zeros_at.append(n)  # sentinel, so the zero after the last one is always there
    total = 0
    zeros_before = 0  # index in zeros_at of the first zero at or after the start
    for start in range(n):
        k = zeros_before
        total += zeros_at[k] - start  # substrings with no zeros always count
        z = 1
        while k + z - 1 < m:
            # With z zeros, the substring needs at least z * z ones, so its end is at least this far on.
            need = start + z * z + z - 1
            if need > n - 1:
                break
            lo = max(zeros_at[k + z - 1], need)
            hi = zeros_at[k + z] - 1
            if lo <= hi:
                total += hi - lo + 1
            z += 1
        if s[start] == "0":
            zeros_before += 1
    return total
