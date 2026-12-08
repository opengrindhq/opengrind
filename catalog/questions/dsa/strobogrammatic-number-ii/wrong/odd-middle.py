def find_strobogrammatic(n: int) -> list[str]:
    # Wrong on purpose: the middle digit of an odd length may be any digit that turns into a digit.
    outer = [("1", "1"), ("6", "9"), ("8", "8"), ("9", "6")]
    inner = outer + [("0", "0")]
    halves = [("", "")]
    for depth in range(n // 2):
        options = outer if depth == 0 else inner
        halves = [(left + a, right + b) for left, right in halves for a, b in options]
    middles = ["0", "1", "6", "8", "9"] if n % 2 else [""]
    if n == 1:
        return middles
    return [left + m + right[::-1] for left, right in halves for m in middles]
