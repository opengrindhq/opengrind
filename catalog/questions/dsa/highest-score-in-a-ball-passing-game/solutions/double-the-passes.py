from operator import add


def get_max_function_value(receiver: list[int], k: int) -> int:
    n = len(receiver)
    holders = k + 1  # the starting player plus the k players who receive the ball
    jump = list(receiver)  # jump[v]: where the ball is after 2^j passes that begin at v
    span = list(range(n))  # span[v]: the total of the 2^j holders starting at v, v included
    pos = list(range(n))  # pos[s]: where the walk that started at s has got to
    score = [0] * n
    for bit in range(holders.bit_length()):
        if (holders >> bit) & 1:
            score = list(map(add, score, map(span.__getitem__, pos)))
            pos = list(map(jump.__getitem__, pos))
        if holders >> (bit + 1):
            span = list(map(add, span, map(span.__getitem__, jump)))
            jump = list(map(jump.__getitem__, jump))
    return max(score)
