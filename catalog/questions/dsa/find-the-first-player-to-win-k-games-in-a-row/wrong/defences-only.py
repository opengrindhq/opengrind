from collections import deque


def find_winning_player(skills: list[int], k: int) -> int:
    # Wrong on purpose: a new front player starts at 0, so the win that took the front is not counted.
    strongest = max(range(len(skills)), key=lambda i: skills[i])
    queue = deque(range(1, len(skills)))
    champion = 0
    streak = 0
    while champion != strongest and streak < k:
        challenger = queue.popleft()
        if skills[champion] > skills[challenger]:
            queue.append(challenger)
            streak += 1
        else:
            queue.append(champion)
            champion = challenger
            streak = 0
    return champion
