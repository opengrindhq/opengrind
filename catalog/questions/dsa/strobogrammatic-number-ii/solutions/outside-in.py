def find_strobogrammatic(n: int) -> list[str]:
    if n == 1:
        return ["0", "1", "8"]
    outer = [("1", "1"), ("6", "9"), ("8", "8"), ("9", "6")]
    inner = outer + [("0", "0")]
    # Each pair fills one place from the left and its turned digit from the right.
    halves = [("", "")]
    for depth in range(n // 2):
        options = outer if depth == 0 else inner
        halves = [(left + a, right + b) for left, right in halves for a, b in options]
    middles = ["0", "1", "8"] if n % 2 else [""]
    return [left + m + right[::-1] for left, right in halves for m in middles]
