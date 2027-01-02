from collections import deque


def find_winning_player(skills: list[int], k: int) -> int:
    queue = deque(range(1, len(skills)))
    champion = 0
    streak = 0
    while streak < k:
        challenger = queue.popleft()
        if skills[champion] > skills[challenger]:
            loser = challenger
            streak += 1
        else:
            loser = champion
            champion = challenger
            streak = 1
        queue.append(loser)
    return champion
