def count_pairs(a: list[int], left: list[int], right: list[int]) -> list[int]:
    # Wrong on purpose: counts only positions holding the same value, not the same set of primes.
    answers = []
    for l, r in zip(left, right):
        seen: dict[int, int] = {}
        total = 0
        for x in a[l:r + 1]:
            total += seen.get(x, 0)
            seen[x] = seen.get(x, 0) + 1
        answers.append(total)
    return answers
