def min_time(skill: list[int], mana: list[int]) -> int:
    start = 0
    for m in mana[:-1]:
        # Bug: starts the next potion once the first wizard is free, and never looks at the later wizards.
        start += skill[0] * m
    return start + sum(skill) * mana[-1]
