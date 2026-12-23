def subsets_with_dup(nums):
    ordered = sorted(nums)
    out = []
    path = []

    def build(start):
        out.append(path[:])
        for i in range(start, len(ordered)):
            # Equal values are next to each other. A repeat that is not the first choice here would start the same subset again.
            if i > start and ordered[i] == ordered[i - 1]:
                continue
            path.append(ordered[i])
            build(i + 1)
            path.pop()

    build(0)
    return out
