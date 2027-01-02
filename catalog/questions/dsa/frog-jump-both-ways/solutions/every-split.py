def jump_lengths(trip: list[int]) -> list[int]:
    return [b - a for a, b in zip(trip, trip[1:])]


def max_jump(stones: list[int]) -> int:
    middle = len(stones) - 2  # the stones between the first and the last
    best = stones[-1] - stones[0]  # no jump can be longer
    # Each bit of `split` sends one middle stone to the trip out (1) or the trip back (0).
    for split in range(2 ** middle):
        out, back = [stones[0]], [stones[0]]
        for i in range(middle):
            if (split >> i) % 2 == 1:
                out.append(stones[i + 1])
            else:
                back.append(stones[i + 1])
        out.append(stones[-1])
        back.append(stones[-1])
        out_jumps = jump_lengths(out)
        back_jumps = jump_lengths(back)
        cost = max(max(out_jumps), max(back_jumps))
        best = min(best, cost)
    return best
