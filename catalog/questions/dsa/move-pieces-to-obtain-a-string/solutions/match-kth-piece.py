def can_change(start: str, target: str) -> bool:
    # Pair each piece of start with the same-numbered piece of target, found by scanning from the front.
    starts = [i for i, c in enumerate(start) if c != "_"]
    for k, i in enumerate(starts):
        seen = -1
        j = -1
        for idx, ch in enumerate(target):
            if ch != "_":
                seen += 1
                if seen == k:
                    j = idx
                    break
        if j == -1 or target[j] != start[i]:
            return False
        if start[i] == "L" and j > i:
            return False
        if start[i] == "R" and j < i:
            return False
    return sum(1 for ch in target if ch != "_") == len(starts)
