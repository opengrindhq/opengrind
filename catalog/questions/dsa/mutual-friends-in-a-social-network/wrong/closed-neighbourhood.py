def common_friends(friends: list[list[int]], a: int, b: int) -> list[int]:
    # Wrong on purpose: adds each person to their own friend list.
    near_a = set(friends[a]) | {a}
    near_b = set(friends[b]) | {b}
    return sorted(near_a & near_b)
