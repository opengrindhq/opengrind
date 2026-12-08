def rotate_string(s: str, goal: str) -> bool:
    # Every shift of s is a piece of s + s, so one search covers them all.
    return len(s) == len(goal) and goal in s + s
