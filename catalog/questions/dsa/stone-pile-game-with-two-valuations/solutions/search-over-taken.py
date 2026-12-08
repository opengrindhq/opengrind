from functools import lru_cache


def stone_pile_result(alice_values: list[int], bob_values: list[int]) -> int:
    n = len(alice_values)
    everything = (1 << n) - 1

    @lru_cache(maxsize=None)
    def lead(taken: int, alice_to_move: bool) -> int:
        # The mover's points minus the other player's, from the stones still in the pile, with best play.
        if taken == everything:
            return 0
        values = alice_values if alice_to_move else bob_values
        return max(
            values[i] - lead(taken | (1 << i), not alice_to_move)
            for i in range(n)
            if not taken & (1 << i)
        )

    result = lead(0, True)
    return (result > 0) - (result < 0)
