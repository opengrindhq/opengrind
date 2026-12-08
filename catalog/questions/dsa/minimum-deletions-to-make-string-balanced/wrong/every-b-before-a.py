def minimum_deletions(s: str) -> int:
    # Wrong on purpose: deletes every b that has an a somewhere after it.
    count = 0
    seen_a_after = False
    for ch in reversed(s):
        if ch == "a":
            seen_a_after = True
        elif seen_a_after:
            count += 1
    return count
