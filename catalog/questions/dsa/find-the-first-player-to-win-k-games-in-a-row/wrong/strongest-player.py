def find_winning_player(skills: list[int], k: int) -> int:
    # Wrong on purpose: assumes the strongest player always gets k wins first.
    return max(range(len(skills)), key=lambda i: skills[i])
