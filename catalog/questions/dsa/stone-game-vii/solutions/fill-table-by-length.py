def stone_game_vii(stones: list[int]) -> int:
    n = len(stones)
    prefix = [0] * (n + 1)
    for i, x in enumerate(stones):
        prefix[i + 1] = prefix[i] + x
    # gap[i] is the best gap for the row starting at i, for the length being filled in.
    gap = [0] * n
    for length in range(2, n + 1):
        filled = [0] * (n - length + 1)
        for i in range(n - length + 1):
            j = i + length - 1
            take_left = (prefix[j + 1] - prefix[i + 1]) - gap[i + 1]
            take_right = (prefix[j] - prefix[i]) - gap[i]
            filled[i] = max(take_left, take_right)
        gap = filled
    return gap[0]
