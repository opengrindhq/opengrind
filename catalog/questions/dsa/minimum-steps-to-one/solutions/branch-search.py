def min_steps(n: int) -> int:
    if n == 1:
        return 0
    moves = [n - 1]
    if n % 2 == 0:
        moves.append(n // 2)
    if n % 3 == 0:
        moves.append(n // 3)
    return 1 + min(min_steps(m) for m in moves)
