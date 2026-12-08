from collections import Counter


def watched_videos_by_friends(watched_videos: list[list[str]], friends: list[list[int]], id: int, level: int) -> list[str]:
    # Wrong on purpose: takes `level` friendship steps but never remembers who was already reached,
    # so a walk that loops back counts people who are closer than `level`.
    reached = {id}
    for _ in range(level):
        reached = {other for person in reached for other in friends[person]}
    counts = Counter()
    for person in reached:
        counts.update(set(watched_videos[person]))
    return sorted(counts, key=lambda video: (counts[video], video))
