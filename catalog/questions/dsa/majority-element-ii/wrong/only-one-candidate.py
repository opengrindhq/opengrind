def majority_element(nums: list[int]) -> list[int]:
    # Wrong on purpose: keeps a single candidate, so at most one value comes back.
    candidate, votes = None, 0
    for v in nums:
        if votes == 0:
            candidate = v
        votes += 1 if v == candidate else -1
    if candidate is not None and 3 * nums.count(candidate) > len(nums):
        return [candidate]
    return []
