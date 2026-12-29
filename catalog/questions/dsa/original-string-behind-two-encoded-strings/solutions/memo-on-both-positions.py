def possibly_equals(s1: str, s2: str) -> bool:
    n1, n2 = len(s1), len(s2)
    memo = {}

    def readings(s, i):
        # A run of digits can split into several numbers, so each prefix of the run is one reading.
        end = i
        while end < len(s) and s[end].isdigit():
            end += 1
        return [s[i:stop] for stop in range(i + 1, end + 1)]

    def can(i, j, gap):
        # gap: characters of the original that s1 has passed beyond s2 (negative when s2 is ahead).
        # Only the string that is behind moves, so the one ahead waits for it.
        if i == n1 and j == n2:
            return gap == 0
        state = (i, j, gap)
        known = memo.get(state)
        if known is not None:
            return known
        works = False
        if gap > 0:
            if j < n2:
                if s2[j].isdigit():
                    for piece in readings(s2, j):
                        if can(i, j + len(piece), gap - int(piece)):
                            works = True
                            break
                else:
                    piece = s2[j]
                    works = can(i, j + 1, gap - 1)
        elif gap < 0:
            if i < n1:
                if s1[i].isdigit():
                    for piece in readings(s1, i):
                        if can(i + len(piece), j, gap + int(piece)):
                            works = True
                            break
                else:
                    piece = s1[i]
                    works = can(i + 1, j, gap + 1)
        else:
            # Both strings stand at the same place in the original.
            if i < n1 and s1[i].isdigit():
                for piece in readings(s1, i):
                    if can(i + len(piece), j, int(piece)):
                        works = True
                        break
            if not works and j < n2 and s2[j].isdigit():
                for piece in readings(s2, j):
                    if can(i, j + len(piece), -int(piece)):
                        works = True
                        break
            if not works and i < n1 and j < n2 and s1[i].isalpha() and s1[i] == s2[j]:
                piece = s1[i]
                works = can(i + 1, j + 1, 0)
        memo[state] = works
        return works

    answer = can(0, 0, 0)
    return answer
