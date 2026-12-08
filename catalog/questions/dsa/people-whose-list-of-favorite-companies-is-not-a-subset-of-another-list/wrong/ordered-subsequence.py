def people_indexes(favorite_companies: list[list[str]]) -> list[int]:
    # Wrong on purpose: a list counts as inside another only when its names appear in the same order.
    def is_subsequence(part, whole):
        k = 0
        for name in whole:
            if k < len(part) and part[k] == name:
                k += 1
        return k == len(part)

    result = []
    for i, mine in enumerate(favorite_companies):
        inside_other = any(
            j != i and len(other) > len(mine) and is_subsequence(mine, other)
            for j, other in enumerate(favorite_companies)
        )
        if not inside_other:
            result.append(i)
    return result
