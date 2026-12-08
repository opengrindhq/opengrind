def deck_revealed_increasing(deck: list[int]) -> list[int]:
    positions = list(range(len(deck)))
    answer = [0] * len(deck)
    for value in sorted(deck):
        answer[positions.pop(0)] = value
        if positions:
            positions.append(positions.pop(0))
    return answer
