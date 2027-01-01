def count_safe_squares(n, knights, rooks, bishops, queens):
    pieces = [(pr, pc, "N") for pr, pc in knights] + [(pr, pc, "R") for pr, pc in rooks]
    pieces += [(pr, pc, "B") for pr, pc in bishops] + [(pr, pc, "Q") for pr, pc in queens]
    occupied = [[False] * n for _ in range(n)]
    for pr, pc, _ in pieces:
        occupied[pr][pc] = True
    count = 0
    for r in range(n):
        for c in range(n):
            if occupied[r][c]:
                continue
            attackers = []
            for pr, pc, kind in pieces:
                down, across = r - pr, c - pc
                if kind == "N":
                    if abs(down * across) == 2:
                        attackers.append((pr, pc))
                    continue
                straight, diagonal = down == 0 or across == 0, abs(down) == abs(across)
                if not (straight and kind in "RQ" or diagonal and kind in "BQ"):
                    continue
                # One step from the piece towards the square. Any piece met before the square blocks the attack.
                dr, dc = (down > 0) - (down < 0), (across > 0) - (across < 0)
                nr, nc = pr + dr, pc + dc
                while (nr, nc) != (r, c) and not occupied[nr][nc]:
                    nr, nc = nr + dr, nc + dc
                if (nr, nc) == (r, c):
                    attackers.append((pr, pc))
            if not attackers:
                count += 1
    return count
