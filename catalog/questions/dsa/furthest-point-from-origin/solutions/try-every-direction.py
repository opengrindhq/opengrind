def furthest_distance_from_origin(moves: str) -> int:
    taken = [""] * len(moves)  # the direction of each step on the walk being tried

    def walk(step: int, position: int) -> int:
        if step == len(moves):
            distance = abs(position)
            return distance
        choices = "LR" if moves[step] == "_" else moves[step]
        best = 0
        for choice in choices:
            taken[step] = choice
            shift = 1 if choice == "R" else -1
            best = max(best, walk(step + 1, position + shift))
        taken[step] = ""
        return best

    return walk(0, 0)
