def stone_game_vii(stones: list[int]) -> int:
    def best(row: tuple[int, ...]) -> int:
        if len(row) == 1:
            return 0
        total = sum(row)
        take_left = (total - row[0]) - best(row[1:])
        take_right = (total - row[-1]) - best(row[:-1])
        return max(take_left, take_right)

    return best(tuple(stones))
