from bisect import bisect_left


def targets(after, f, start):
    need = [0] * 10
    for e in range(10):
        avail = after[e][start]
        if e == f:
            if avail == 0:
                return None
            need[e] = avail if avail % 2 == 1 else avail - 1
        else:
            need[e] = avail - avail % 2
    return need


def largest_even_subsequence(digits: str) -> str:
    n = len(digits)
    pos = [[] for _ in range(10)]
    for i, ch in enumerate(digits):
        pos[ord(ch) - 48].append(i)
    # after[e][i] counts the digit e in digits[i:]
    after = [[0] * (n + 1) for _ in range(10)]
    for i in range(n - 1, -1, -1):
        for e in range(10):
            after[e][i] = after[e][i + 1]
        after[ord(digits[i]) - 48][i] += 1
    best_digit, best_len = -1, 0
    for f in range(9, 0, -1):
        if not pos[f]:
            continue
        need = targets(after, f, pos[f][0] + 1)
        if need is None:
            continue
        length = 1 + sum(need)
        if length > best_len:
            best_digit, best_len = f, length
    if best_digit < 0:
        return "0"
    p = pos[best_digit][0] + 1
    need = targets(after, best_digit, p)
    out = [str(best_digit)]
    remaining = best_len - 1
    while remaining > 0:
        for d in range(9, -1, -1):
            if need[d] == 0:
                continue
            j = bisect_left(pos[d], p)
            if j == len(pos[d]):
                continue
            q = pos[d][j]
            need[d] -= 1
            if all(need[e] <= after[e][q + 1] for e in range(10)):
                out.append(str(d))
                p = q + 1
                remaining -= 1
                break
            need[d] += 1
    return "".join(out)
