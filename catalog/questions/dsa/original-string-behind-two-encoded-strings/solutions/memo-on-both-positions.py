from functools import lru_cache


def possibly_equals(s1: str, s2: str) -> bool:
    n1, n2 = len(s1), len(s2)

    def readings(s, i):
        # A run of digits can split into several numbers, so each prefix of the run is one reading.
        end = i
        while end < len(s) and s[end].isdigit():
            end += 1
        return [(t, int(s[i:i + t])) for t in range(1, end - i + 1)]

    @lru_cache(maxsize=None)
    def can(i, j, gap):
        # gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
        # Only the string that is behind moves, so the one ahead waits for it.
        if i == n1 and j == n2:
            return gap == 0
        if gap > 0:
            if j == n2:
                return False
            if s2[j].isdigit():
                return any(can(i, j + t, gap - k) for t, k in readings(s2, j))
            return can(i, j + 1, gap - 1)
        if gap < 0:
            if i == n1:
                return False
            if s1[i].isdigit():
                return any(can(i + t, j, gap + k) for t, k in readings(s1, i))
            return can(i + 1, j, gap + 1)
        # Both strings stand at the same place in the original.
        if i < n1 and s1[i].isdigit():
            if any(can(i + t, j, k) for t, k in readings(s1, i)):
                return True
        if j < n2 and s2[j].isdigit():
            if any(can(i, j + t, -k) for t, k in readings(s2, j)):
                return True
        if i < n1 and j < n2 and s1[i].isalpha() and s1[i] == s2[j]:
            return can(i + 1, j + 1, 0)
        return False

    return can(0, 0, 0)
