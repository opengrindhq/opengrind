from operator import add


def get_max_function_value(receiver: list[int], k: int) -> int:
    # Wrong on purpose: the pass count sits in a signed 32-bit int, so large values wrap around.
    k = (k + 2**31) % 2**32 - 2**31
    n = len(receiver)
    holders = k + 1
    jump = list(receiver)
    span = list(range(n))
    pos = list(range(n))
    score = [0] * n
    for bit in range(holders.bit_length()):
        if (holders >> bit) & 1:
            score = list(map(add, score, map(span.__getitem__, pos)))
            pos = list(map(jump.__getitem__, pos))
        if holders >> (bit + 1):
            span = list(map(add, span, map(span.__getitem__, jump)))
            jump = list(map(jump.__getitem__, jump))
    return max(score)
