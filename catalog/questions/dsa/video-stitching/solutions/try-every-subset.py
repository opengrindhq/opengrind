from itertools import combinations


def video_stitching(clips: list[list[int]], time: int) -> int:
    # Try every set of clips, smallest sets first, and return the first one that covers the event.
    for size in range(1, len(clips) + 1):
        for chosen in combinations(clips, size):
            reach = covered_to(chosen)
            if reach >= time:
                return size
    return -1


def covered_to(chosen) -> int:
    # How far these clips cover from 0 without a gap.
    reach = 0
    for start, end in sorted(chosen):
        if start > reach:
            break
        reach = max(reach, end)
    return reach
