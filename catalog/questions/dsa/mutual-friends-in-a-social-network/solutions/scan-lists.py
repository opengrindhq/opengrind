def common_friends(friends: list[list[int]], a: int, b: int) -> list[int]:
    out = []
    for x in friends[a]:
        if x in friends[b]:
            out.append(x)
    return sorted(out)
