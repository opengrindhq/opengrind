def shortest_to_char(s: str, c: str) -> list[int]:
    places = [i for i, ch in enumerate(s) if ch == c]
    answer = []
    for i in range(len(s)):
        gaps = [abs(i - place) for place in places]
        nearest = min(gaps)
        answer.append(nearest)
    return answer
