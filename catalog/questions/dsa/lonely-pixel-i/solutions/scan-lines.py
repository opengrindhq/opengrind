def count_lonely_pixels(picture):
    m, n = len(picture), len(picture[0])
    total = 0
    for i in range(m):
        for j in range(n):
            if picture[i][j] != "B":
                continue
            alone = True
            for k in range(n):
                if k != j and picture[i][k] == "B":
                    alone = False
                    break
            if alone:
                for k in range(m):
                    if k != i and picture[k][j] == "B":
                        alone = False
                        break
            if alone:
                total += 1
    return total
