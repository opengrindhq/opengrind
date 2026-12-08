def dig_artifacts(n, artifacts, dig):
    dug = {(r, c) for r, c in dig}
    count = 0
    for r1, c1, r2, c2 in artifacts:
        if all((r, c) in dug for r in range(r1, r2 + 1) for c in range(c1, c2 + 1)):
            count += 1
    return count
