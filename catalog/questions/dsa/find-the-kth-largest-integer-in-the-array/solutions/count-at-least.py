def kth_largest_number(nums: list[str], k: int) -> str:
    # The answer is the largest value that at least k entries are greater than or equal to.
    def rank(text: str) -> tuple[int, str]:
        return (len(text), text)

    best = None
    for candidate in nums:
        counted = [other for other in nums if rank(other) >= rank(candidate)]
        at_least = len(counted)
        if at_least >= k and (best is None or rank(candidate) > rank(best)):
            best = candidate
    return best
