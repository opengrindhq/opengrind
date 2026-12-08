def people_indexes(favorite_companies: list[list[str]]) -> list[int]:
    sets = [set(companies) for companies in favorite_companies]
    result = []
    for i, mine in enumerate(sets):
        # Lists are all different, so a list inside another one is always strictly smaller.
        inside_other = any(
            j != i and len(sets[j]) > len(mine) and mine <= sets[j]
            for j in range(len(sets))
        )
        if not inside_other:
            result.append(i)
    return result
