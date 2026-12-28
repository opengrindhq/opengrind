def sniping_detection(user_ids: list[int], timestamps: list[int], k: int, w: int) -> list[list[int]]:
    out = []
    for i in range(len(user_ids)):
        uid, t = user_ids[i], timestamps[i]
        counts = {}  # user -> their bids that count now
        oldest = i + 1
        while oldest > 0 and t - timestamps[oldest - 1] < w:
            oldest -= 1
            user = user_ids[oldest]
            counts[user] = counts.get(user, 0) + 1
        smallest = -1
        for user, count in counts.items():
            if count >= k and (smallest == -1 or user < smallest):
                smallest = user
        qualifies = 1 if counts[uid] >= k else 0
        out.append([qualifies, smallest])
    return out
