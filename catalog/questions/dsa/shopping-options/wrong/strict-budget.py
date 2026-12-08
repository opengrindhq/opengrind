def count_options(pants: list[int], shirts: list[int], shoes: list[int], skirts: list[int], budget: int) -> int:
    # Wrong on purpose: the budget is treated as exclusive, so a total exactly on it is dropped.
    def pair_sums(a: list[int], b: list[int]) -> list[int]:
        return sorted(x + y for x in a for y in b)

    left = pair_sums(pants, shirts)
    right = pair_sums(shoes, skirts)
    total = 0
    j = len(right) - 1
    for l in left:
        while j >= 0 and l + right[j] >= budget:
            j -= 1
        if j < 0:
            break
        total += j + 1
    return total
