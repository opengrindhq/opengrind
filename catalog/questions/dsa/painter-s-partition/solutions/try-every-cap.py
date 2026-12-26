def min_paint_time(painters: int, boards: list[int], unit_time: int) -> int:
    # The longest board goes to one painter, so no smaller cap can work. The sum of all the boards always does.
    for cap in range(max(boards), sum(boards) + 1):
        # Fill each painter in turn. A board opens a new painter only when it would push the open one over the cap.
        runs, totals = [[]], [0]
        for board in boards:
            before = totals[-1]
            grown = before + board
            if grown > cap:
                runs.append([board])
                totals.append(board)
            else:
                runs[-1].append(board)
                totals[-1] = grown
        needed = len(runs)
        if needed <= painters:
            return cap * unit_time % 10000003
