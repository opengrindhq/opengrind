from collections import deque


def deck_revealed_increasing(deck: list[int]) -> list[int]:
    sorted_deck = sorted(deck)
    # The queue holds the positions still in the deck, top first.
    queue = deque(range(len(deck)))
    answer = [0] * len(deck)
    for value in sorted_deck:
        position = queue.popleft()
        answer[position] = value
        if queue:
            queue.append(queue.popleft())
    return answer
