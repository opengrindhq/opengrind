from operator import add


def get_max_function_value(receiver: list[int], k: int) -> int:
    n = len(receiver)
    holders = k + 1  # the starting player plus the k players who receive the ball
    # One block from each player v, 1 holder long at first and twice as long after each doubling.
    span = list(range(n))  # span[v]: the total of the block's holders, v included
    jump = list(receiver)  # jump[v]: who gets the ball right after the block
    score = [0] * n  # score[s]: the total so far of the walk that started at s
    pos = list(range(n))  # pos[s]: the next holder that walk has to count
    for bit in range(holders.bit_length()):
        digit = (holders >> bit) & 1
        if digit == 1:
            score = list(map(add, score, map(span.__getitem__, pos)))
            pos = list(map(jump.__getitem__, pos))
        if holders >> (bit + 1):
            span = list(map(add, span, map(span.__getitem__, jump)))
            jump = list(map(jump.__getitem__, jump))
    return max(score)
