from collections import deque


def find_the_winner(n: int, k: int) -> int:
    friends = deque(range(1, n + 1))
    while len(friends) > 1:
        # Bring the k-th friend counted to the front, then remove them.
        friends.rotate(-(k - 1))
        friends.popleft()
    return friends[0]
