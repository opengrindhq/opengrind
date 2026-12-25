def minimum_deletions(s: str) -> int:
    deletions = 0  # fewest deletions that balance the part read so far
    b_seen = 0  # the b's read so far
    for ch in s:
        if ch == "b":
            b_seen += 1  # a b at the end always fits, so it costs nothing yet
        else:
            delete_this = deletions + 1  # this a goes, on top of the best so far
            keep_this = b_seen  # this a stays, so every b before it goes
            deletions = min(delete_this, keep_this)
    return deletions
