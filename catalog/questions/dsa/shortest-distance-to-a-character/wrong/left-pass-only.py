def shortest_to_char(s: str, c: str) -> list[int]:
    # Wrong on purpose: measures only to copies of c on the left, so a closer copy on the right is missed.
    n = len(s)
    answer = []
    last = None
    for i, ch in enumerate(s):
        if ch == c:
            last = i
        answer.append(i - last if last is not None else n)
    return answer
