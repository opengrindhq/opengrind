def batting_stats(bowlers: list[int], batsmen: list[int]) -> list[list[int]]:
    result = []
    for bat in batsmen:
        runs = dots = outs = 0  # fresh counts for every batsman
        bat_double = 2 * bat
        for bowl in bowlers:
            bowl_double = 2 * bowl
            if bat >= bowl_double:
                runs += 6
            elif bowl >= bat_double:
                outs += 1
            elif bat > bowl:
                runs += 1
            else:
                dots += 1
        average = runs // outs if outs else 0
        result.append([runs, dots, outs, average])
    return result
