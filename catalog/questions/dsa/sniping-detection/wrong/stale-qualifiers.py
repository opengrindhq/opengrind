from collections import defaultdict, deque


def sniping_detection(user_ids: list[int], timestamps: list[int], k: int, w: int) -> list[list[int]]:
    # Wrong on purpose: a user stays a qualifier after their bids expire.
    windows = defaultdict(deque)
    qualified = set()
    out = []
    for uid, t in zip(user_ids, timestamps):
        dq = windows[uid]
        dq.append(t)
        while dq and dq[0] <= t - w:
            dq.popleft()
        if len(dq) >= k:
            qualified.add(uid)
        out.append([1 if len(dq) >= k else 0, min(qualified) if qualified else -1])
    return out
