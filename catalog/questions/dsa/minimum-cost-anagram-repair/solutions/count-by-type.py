def min_repair_cost(s: str, t: str) -> int:
    s_left = [0] * 26
    t_left = [0] * 26
    for ch in s:
        s_left[ord(ch) - ord('a')] += 1
    for ch in t:
        t_left[ord(ch) - ord('a')] += 1
    # A letter both strings share costs nothing, so cancel those first.
    for i in range(26):
        same = min(s_left[i], t_left[i])
        s_left[i] -= same
        t_left[i] -= same
    s_vow = 0
    t_vow = 0
    for i in range(26):
        if chr(97 + i) in 'aeiou':
            s_vow += s_left[i]
            t_vow += t_left[i]
    m = sum(s_left)
    s_con = m - s_vow
    t_con = m - t_vow
    cross = min(s_vow, t_con) + min(s_con, t_vow)
    return 2 * m - cross
