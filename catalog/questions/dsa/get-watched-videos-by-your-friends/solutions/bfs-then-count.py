from collections import Counter, deque


def watched_videos_by_friends(watched_videos: list[list[str]], friends: list[list[int]], id: int, level: int) -> list[str]:
    # Friendship steps from you to each person, found by growing outward one step at a time.
    steps = {id: 0}
    queue = deque([id])
    while queue:
        person = queue.popleft()
        if steps[person] == level:
            continue
        for other in friends[person]:
            if other not in steps:
                steps[other] = steps[person] + 1
                queue.append(other)
    counts = Counter()
    for person, distance in steps.items():
        if distance == level:
            counts.update(set(watched_videos[person]))
    return sorted(counts, key=lambda video: (counts[video], video))
