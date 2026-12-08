def min_steps(s, t):
    need = [0] * 26
    for ch in s:
        need[ord(ch) - ord("a")] += 1
    for ch in t:
        need[ord(ch) - ord("a")] -= 1
    return sum(x for x in need if x > 0)
