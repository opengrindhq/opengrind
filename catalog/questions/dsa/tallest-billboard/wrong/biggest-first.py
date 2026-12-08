def tallest_billboard(rods: list[int]) -> int:
    # Wrong on purpose: biggest rods first, each on the shorter post unless that would overtake the other post.
    tall = short = 0
    for rod in sorted(rods, reverse=True):
        if short + rod <= tall:
            short += rod
        else:
            tall += rod
    return short if short == tall else 0
