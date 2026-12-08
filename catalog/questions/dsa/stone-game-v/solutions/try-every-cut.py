def stone_game_v(stone_value: list[int]) -> int:
    n = len(stone_value)
    prefix = [0] * (n + 1)
    for i, value in enumerate(stone_value):
        prefix[i + 1] = prefix[i] + value
    memo = {}

    def solve(l, r):
        if l == r:
            return 0
        if (l, r) not in memo:
            result = 0
            for k in range(l, r):
                left = prefix[k + 1] - prefix[l]
                right = prefix[r + 1] - prefix[k + 1]
                keep_left = left + solve(l, k)
                keep_right = right + solve(k + 1, r)
                if left < right:
                    option = keep_left
                elif left > right:
                    option = keep_right
                else:
                    option = max(keep_left, keep_right)
                result = max(result, option)
            memo[(l, r)] = result
        return memo[(l, r)]

    return solve(0, n - 1)
