def deck_revealed_increasing(deck: list[int]) -> list[int]:
    sorted_deck = sorted(deck)
    positions = list(range(len(deck)))
    answer = [0] * len(deck)
    for value in sorted_deck:
        # Taking the front of a list moves every later item one place forward.
        position = positions.pop(0)
        answer[position] = value
        if positions:
            positions.append(positions.pop(0))
    return answer
