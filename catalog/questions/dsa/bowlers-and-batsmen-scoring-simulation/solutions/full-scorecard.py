def batting_stats(bowlers: list[int], batsmen: list[int]) -> list[list[int]]:
    card = []
    for bat in batsmen:
        row = []
        card.append(row)
        bat_double = 2 * bat
        for bowl in bowlers:
            bowl_double = 2 * bowl
            if bat >= bowl_double:
                ball = "six"
            elif bowl >= bat_double:
                ball = "out"
            elif bat > bowl:
                ball = "one"
            else:
                ball = "dot"
            row.append(ball)
    result = []
    for row in card:
        sixes = row.count("six")
        ones = row.count("one")
        dots = row.count("dot")
        outs = row.count("out")
        runs = 6 * sixes + ones
        average = runs // outs if outs else 0
        result.append([runs, dots, outs, average])
    return result
