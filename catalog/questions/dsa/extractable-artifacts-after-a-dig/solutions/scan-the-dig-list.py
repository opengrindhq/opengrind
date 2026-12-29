def dig_artifacts(n, artifacts, dig):
    count = 0
    for r1, c1, r2, c2 in artifacts:
        cells = [(r, c) for r in range(r1, r2 + 1) for c in range(c1, c2 + 1)]
        whole = True
        for r, c in cells:
            found = False
            for j in range(len(dig)):
                if dig[j][0] == r and dig[j][1] == c:
                    found = True
                    break
            if not found:
                whole = False
                break
        if whole:
            count += 1
    return count
