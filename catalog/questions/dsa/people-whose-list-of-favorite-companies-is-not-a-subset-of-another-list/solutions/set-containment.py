def people_indexes(favorite_companies: list[list[str]]) -> list[int]:
    sets = [set(companies) for companies in favorite_companies]
    result = []
    for i, mine in enumerate(favorite_companies):
        holder = -1  # someone whose list holds all of mine
        for j, other in enumerate(sets):
            # No two lists are the same, so only a longer list can hold all of mine.
            if j == i or len(other) <= len(mine):
                continue
            found = 0
            for name in mine:
                if name not in other:
                    break  # one missing name is enough
                found += 1
            if found == len(mine):
                holder = j
                break
        if holder == -1:
            result.append(i)
    return result
