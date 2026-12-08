def avoid_flood(rains: list[int]) -> list[int]:
    # Wrong on purpose: on a dry day, dry the lowest-numbered full lake, without looking at when it rains again.
    ans, full = [], set()
    for lake in rains:
        if lake > 0:
            if lake in full:
                return []
            full.add(lake)
            ans.append(-1)
        elif full:
            dried = min(full)
            full.remove(dried)
            ans.append(dried)
        else:
            ans.append(1)
    return ans
