from functools import lru_cache


def sum_game(num: str) -> bool:
    half = len(num) // 2
    total_marks = num.count("?")

    @lru_cache(maxsize=None)
    def alice_wins(state: str) -> bool:
        marks = state.count("?")
        if marks == 0:
            return sum(map(int, state[:half])) != sum(map(int, state[half:]))
        alice_to_move = (total_marks - marks) % 2 == 0
        outcomes = (
            alice_wins(state[:i] + str(d) + state[i + 1:])
            for i, ch in enumerate(state) if ch == "?"
            for d in range(10)
        )
        return any(outcomes) if alice_to_move else all(outcomes)

    return alice_wins(num)
