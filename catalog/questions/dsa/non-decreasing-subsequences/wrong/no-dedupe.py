def find_subsequences(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: no check for values already tried at this step, so repeats are listed again.
    found = []
    path = []

    def extend(start: int) -> None:
        if len(path) >= 2:
            found.append(list(path))
        for i in range(start, len(nums)):
            if path and nums[i] < path[-1]:
                continue
            path.append(nums[i])
            extend(i + 1)
            path.pop()

    extend(0)
    return found
