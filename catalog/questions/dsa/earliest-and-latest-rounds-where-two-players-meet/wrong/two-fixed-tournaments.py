def earliest_and_latest(n: int, first_player: int, second_player: int) -> list[int]:
    # Wrong on purpose: plays two fixed tournaments, one where front players win every other game and one where back players do.
    rounds = []
    for prefer_front in (True, False):
        row = list(range(1, n + 1))
        rnd = 0
        while True:
            rnd += 1
            m = len(row)
            nxt = []
            met = False
            for i in range(m // 2):
                a, b = row[i], row[m - 1 - i]
                if {a, b} == {first_player, second_player}:
                    met = True
                    break
                if a in (first_player, second_player):
                    winner = a
                elif b in (first_player, second_player):
                    winner = b
                else:
                    winner = a if prefer_front else b
                nxt.append(winner)
            if met:
                rounds.append(rnd)
                break
            if m % 2:
                nxt.append(row[m // 2])
            row = sorted(nxt)
    return [min(rounds), max(rounds)]
