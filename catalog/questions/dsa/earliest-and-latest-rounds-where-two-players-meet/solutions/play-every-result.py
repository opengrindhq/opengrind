from itertools import product


def earliest_and_latest(n: int, first_player: int, second_player: int) -> list[int]:
    ours = [first_player, second_player]

    def play(row, round_number):
        # The earliest and latest round our two can meet, from this row of players on.
        size = len(row)
        if row.index(first_player) + row.index(second_player) == size - 1:
            return [round_number, round_number]
        sure = [row[size // 2]] if size % 2 == 1 else []  # players who go on whatever happens
        open_games = []  # games between two other players
        for i in range(size // 2):
            front, back = row[i], row[size - 1 - i]
            if front in ours:
                sure.append(front)
            elif back in ours:
                sure.append(back)
            else:
                open_games.append([front, back])
        early, late = n, 0
        # picked holds one winner from each open game; product gives every mix of them.
        for picked in product(*open_games):
            soonest, last = play(sorted([*sure, *picked]), round_number + 1)
            early, late = min(early, soonest), max(late, last)
        return [early, late]

    early, late = play(list(range(1, n + 1)), 1)
    return [early, late]
