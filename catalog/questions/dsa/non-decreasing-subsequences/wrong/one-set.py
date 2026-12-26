def find_subsequences(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: one set of tried values for the whole search, not a new one for each place.
    found = []
    path = []
    tried = set()

    def extend(start: int) -> None:
        if len(path) >= 2:
            found.append(list(path))
        for i in range(start, len(nums)):
            value = nums[i]
            if path and value < path[-1]:
                continue
            if value in tried:
                continue
            tried.add(value)
            path.append(value)
            extend(i + 1)
            path.pop()

    extend(0)
    return found
