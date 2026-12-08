from collections import deque


def deck_revealed_increasing(deck: list[int]) -> list[int]:
    # Wrong on purpose: works backward from the largest card, but moves the top card to the bottom
    # instead of moving the bottom card to the top.
    arranged = deque()
    for value in sorted(deck, reverse=True):
        if arranged:
            arranged.append(arranged.popleft())
        arranged.appendleft(value)
    return list(arranged)
