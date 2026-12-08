from collections import deque


def deck_revealed_increasing(deck: list[int]) -> list[int]:
    # The queue holds the positions in the order the reveal routine reaches them.
    order = deque(range(len(deck)))
    answer = [0] * len(deck)
    for value in sorted(deck):
        answer[order.popleft()] = value
        if order:
            order.append(order.popleft())
    return answer
