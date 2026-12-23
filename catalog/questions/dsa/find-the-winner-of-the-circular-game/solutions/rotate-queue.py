from collections import deque


def find_the_winner(n: int, k: int) -> int:
    # The front of the queue is the friend the round starts at.
    friends = deque(range(1, n + 1))
    while len(friends) > 1:
        # The first k - 1 friends counted go to the back, still in the circle.
        friends.rotate(-(k - 1))
        # The k-th friend counted is now in front, and leaves.
        leaver = friends.popleft()
    return friends[0]
