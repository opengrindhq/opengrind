def stone_game_v(stone_value: list[int]) -> int:
    n = len(stone_value)
    prefix = [0] * (n + 1)
    for i, value in enumerate(stone_value):
        prefix[i + 1] = prefix[i] + value
    memo = {}

    def solve(l, r):
        # The most Alice can still score when stones l to r are left.
        if l == r:
            return 0
        if (l, r) not in memo:
            most = 0
            for k in range(l, r):
                # Cut after stone k.
                left = prefix[k + 1] - prefix[l]
                right = prefix[r + 1] - prefix[k + 1]
                left_later = solve(l, k)
                right_later = solve(k + 1, r)
                if left < right:
                    option = left + left_later
                elif left > right:
                    option = right + right_later
                else:
                    option = max(left + left_later, right + right_later)
                most = max(most, option)
            memo[(l, r)] = most
        return memo[(l, r)]

    answer = solve(0, n - 1)
    return answer
