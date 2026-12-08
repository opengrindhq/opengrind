def is_path_crossing(path: str) -> bool:
    # Wrong on purpose: only a step that reverses the step before it counts as a crossing.
    opposite = {"N": "S", "S": "N", "E": "W", "W": "E"}
    for i in range(1, len(path)):
        if path[i] == opposite[path[i - 1]]:
            return True
    return False
