def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    # Wrong on purpose: measures every ant from the left end, including the ones walking right.
    return max(left + right, default=0)
