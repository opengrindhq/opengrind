def common_friends(friends: list[list[int]], a: int, b: int) -> list[int]:
    theirs = set(friends[b])
    return sorted(x for x in friends[a] if x in theirs)
