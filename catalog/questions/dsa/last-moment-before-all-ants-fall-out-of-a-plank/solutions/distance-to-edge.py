def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    # Each ant falls at its own distance from the end it walks towards; the last one to fall decides the answer.
    return max([0] + left + [n - x for x in right])
