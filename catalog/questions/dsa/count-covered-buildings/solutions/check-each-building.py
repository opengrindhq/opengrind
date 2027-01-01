def count_covered(n: int, xs: list[int], ys: list[int]) -> int:
    count = 0
    for i in range(len(xs)):
        x, y = xs[i], ys[i]
        west = east = south = north = False
        for j in range(len(xs)):
            if j == i:
                continue
            if ys[j] == y:
                if xs[j] < x:
                    west = True
                else:
                    east = True
            elif xs[j] == x:
                if ys[j] < y:
                    south = True
                else:
                    north = True
        if west and east and south and north:
            count += 1
    return count
