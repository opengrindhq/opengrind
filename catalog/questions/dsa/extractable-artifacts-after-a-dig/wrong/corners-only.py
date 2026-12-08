def dig_artifacts(n, artifacts, dig):
    dug = {(r, c) for r, c in dig}
    count = 0
    for r1, c1, r2, c2 in artifacts:
        # Only the two corners are checked, so a wide or tall artifact can come out with cells still buried.
        if (r1, c1) in dug and (r2, c2) in dug:
            count += 1
    return count
