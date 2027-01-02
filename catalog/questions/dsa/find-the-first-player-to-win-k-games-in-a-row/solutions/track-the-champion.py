from collections import deque


def find_winning_player(skills: list[int], k: int) -> int:
    strongest = max(range(len(skills)), key=lambda i: skills[i])
    queue = deque(range(1, len(skills)))
    champion = 0
    streak = 0
    while True:
        if champion == strongest:
            return champion
        challenger = queue.popleft()
        if skills[champion] > skills[challenger]:
            loser = challenger
            streak += 1
        else:
            loser = champion
            champion = challenger
            streak = 1
        queue.append(loser)
        if streak == k:
            return champion
