def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    # Wrong on purpose: measures each ant to its nearer end, whatever way it walks.
    positions = left + right
    return max((min(x, n - x) for x in positions), default=0)
