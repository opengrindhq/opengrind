def stone_pile_result(alice_values: list[int], bob_values: list[int]) -> int:
    n = len(alice_values)
    memo = {}

    def lead(taken: int, alice_to_move: bool) -> int:
        # The mover's points minus the other player's, from the stones still in the pile, with best play.
        if taken in memo:
            return memo[taken]
        left = [i for i in range(n) if not taken >> i & 1]
        if not left:
            return 0
        values = alice_values if alice_to_move else bob_values
        gains = [values[i] for i in left]
        replies = [lead(taken | 1 << i, not alice_to_move) for i in left]  # the other player's lead after each take
        results = [gain - reply for gain, reply in zip(gains, replies)]
        best = max(results)
        memo[taken] = best
        return best

    result = lead(0, True)
    return (result > 0) - (result < 0)
