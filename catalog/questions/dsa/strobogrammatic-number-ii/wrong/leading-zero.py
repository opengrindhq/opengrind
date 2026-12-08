def find_strobogrammatic(n: int) -> list[str]:
    # Wrong on purpose: the outermost pair may also start with 0.
    if n == 1:
        return ["0", "1", "8"]
    pairs = [("0", "0"), ("1", "1"), ("6", "9"), ("8", "8"), ("9", "6")]
    halves = [("", "")]
    for _ in range(n // 2):
        halves = [(left + a, right + b) for left, right in halves for a, b in pairs]
    middles = ["0", "1", "8"] if n % 2 else [""]
    return [left + m + right[::-1] for left, right in halves for m in middles]
