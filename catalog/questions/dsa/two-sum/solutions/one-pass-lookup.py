def two_sum(nums: list[int], target: int) -> list[int]:
    seen: dict[int, int] = {}
    for i, value in enumerate(nums):
        need = target - value  # the only value that finishes a pair with this one
        j = seen.get(need)
        if j is not None:
            return [j, i]
        seen[value] = i
    return []
