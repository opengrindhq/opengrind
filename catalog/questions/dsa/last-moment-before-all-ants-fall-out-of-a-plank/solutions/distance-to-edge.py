def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    # Each ant falls at its own distance from the end it walks towards; the last one to fall decides the answer.
    last = 0
    for x in left:
        fall = x
        last = max(last, fall)
    for x in right:
        fall = n - x
        last = max(last, fall)
    return last
