def stone_game_vii(stones: list[int]) -> int:
    n = len(stones)
    prefix = [0] * (n + 1)
    # prefix[i] is the total of the first i stones.
    for k, x in enumerate(stones):
        prefix[k + 1] = prefix[k] + x
    # gap[i] is the best gap on the stretch that starts at i, for the length filled last. One stone alone gives 0.
    gap = [0] * n
    for length in range(2, n + 1):
        filled = [0] * (n - length + 1)
        for i in range(n - length + 1):
            j = i + length - 1
            # A turn scores what is left of the stretch. Then the other player moves first on that.
            score_left = prefix[j + 1] - prefix[i + 1]
            score_right = prefix[j] - prefix[i]
            after_left = gap[i + 1]
            after_right = gap[i]
            take_left = score_left - after_left
            take_right = score_right - after_right
            filled[i] = max(take_left, take_right)
        gap = filled
    return gap[0]
