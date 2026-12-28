from collections import Counter, deque


def watched_videos_by_friends(watched_videos: list[list[str]], friends: list[list[int]], id: int, level: int) -> list[str]:
    n = len(friends)
    # steps[p] is the fewest friendships from you to person p, or -1 while nobody has reached them.
    steps = [-1] * n
    steps[id] = 0
    queue = deque([id])
    while queue:
        person = queue.popleft()
        if steps[person] == level:
            continue
        for other in friends[person]:
            if steps[other] == -1:
                steps[other] = steps[person] + 1
                queue.append(other)
    counts = Counter()
    for who in range(n):
        if steps[who] == level:
            # A set, so a video this person listed twice still counts once.
            counts.update(set(watched_videos[who]))
    return sorted(counts, key=lambda video: (counts[video], video))
