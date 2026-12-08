def batting_stats(bowlers: list[int], batsmen: list[int]) -> list[list[int]]:
    # Wrong on purpose: a six needs more than double, so an exact double falls through to a single run.
    result = []
    for bat in batsmen:
        runs = dots = outs = 0
        for bowl in bowlers:
            if bat > 2 * bowl:
                runs += 6
            elif bowl >= 2 * bat:
                outs += 1
            elif bat > bowl:
                runs += 1
            else:
                dots += 1
        avg = runs // outs if outs else 0
        result.append([runs, dots, outs, avg])
    return result
