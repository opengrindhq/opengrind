def count_options(pants: list[int], shirts: list[int], shoes: list[int], skirts: list[int], budget: int) -> int:
    def pair_sums(a: list[int], b: list[int]) -> list[int]:
        sums = []
        for x in a:
            for y in b:
                sums.append(x + y)
        ordered = sorted(sums)
        return ordered

    left = pair_sums(pants, shirts)
    right = pair_sums(shoes, skirts)
    ways = 0
    j = len(right) - 1
    for first in left:
        room = budget - first
        # Later left sums leave no more room, so a right sum dropped here never fits again.
        while j >= 0 and right[j] > room:
            j -= 1
        if j < 0:
            break
        # right[j] fits, and so does every sum before it.
        fits = j + 1
        ways += fits
    return ways
