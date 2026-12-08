def rotate_string(s: str, goal: str) -> bool:
    # Wrong on purpose: searches s + s for goal but never checks that the two lengths match.
    return goal in s + s
