def make_anti_palindrome(s: str) -> str:
    n = len(s)
    m = n // 2
    cnt = [0] * 26
    for ch in s:
        cnt[ord(ch) - 97] += 1
    if max(cnt) > m:
        return "-1"
    left = sorted(s)[:m]
    rem = cnt[:]
    half = [0] * 26
    for ch in left:
        rem[ord(ch) - 97] -= 1
        half[ord(ch) - 97] += 1
    right = [0] * m
    # Each open pair takes one letter from the back. A letter whose remaining copies plus open pairs
    # against it exceed the number of open pairs would block the completion, so skip such choices.
    for p in range(m - 1, -1, -1):
        forbid = ord(left[p]) - 97
        viol = [d for d in range(26) if rem[d] + half[d] > p]
        for c in range(26):
            if rem[c] == 0 or c == forbid:
                continue
            if all(d == c or d == forbid for d in viol):
                rem[c] -= 1
                half[forbid] -= 1
                right[p] = c
                break
    return "".join(left) + "".join(chr(97 + c) for c in reversed(right))
