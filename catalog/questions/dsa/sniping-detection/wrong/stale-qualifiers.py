from collections import defaultdict, deque


def sniping_detection(user_ids: list[int], timestamps: list[int], k: int, w: int) -> list[list[int]]:
    # Wrong on purpose: a user stays a qualifier after their bids expire.
    windows = defaultdict(deque)
    qualified = set()
    out = []
    for uid, t in zip(user_ids, timestamps):
        cutoff = t - w
        mine = windows[uid]
        mine.append(t)
        while mine and mine[0] <= cutoff:
            mine.popleft()
        qualifies = 1 if len(mine) >= k else 0
        if qualifies:
            qualified.add(uid)
        smallest = min(qualified) if qualified else -1
        out.append([qualifies, smallest])
    return out
