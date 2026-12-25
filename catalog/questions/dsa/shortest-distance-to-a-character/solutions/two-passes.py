def shortest_to_char(s: str, c: str) -> list[int]:
    n = len(s)
    answer = [n] * n  # n is more than any real distance: no copy met yet
    last = None
    for i in range(n):
        if s[i] == c:
            last = i
        if last is not None:
            gap = i - last
            answer[i] = gap
    last = None
    for i in range(n - 1, -1, -1):
        if s[i] == c:
            last = i
        if last is not None:
            gap = last - i
            answer[i] = min(answer[i], gap)
    return answer
