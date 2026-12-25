def shortest_to_char(s: str, c: str) -> list[int]:
    # Wrong on purpose: measures only to copies of c on the left, so a closer copy on the right is missed.
    n = len(s)
    answer = [n] * n
    last = None
    for i in range(n):
        if s[i] == c:
            last = i
        if last is not None:
            gap = i - last
            answer[i] = gap
    return answer
