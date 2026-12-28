from itertools import product


def sum_game(num: str) -> bool:
    half = len(num) // 2
    total = num.count("?")
    if total == 0:
        return sum(map(int, num[:half])) != sum(map(int, num[half:]))
    solved = {}

    def alice_wins(state: str) -> bool:
        if state in solved:
            return solved[state]
        spots = [i for i, ch in enumerate(state) if ch == "?"]
        alice_turn = (total - len(spots)) % 2 == 0
        for spot, digit in product(spots, range(10)):
            after = state[:spot] + str(digit) + state[spot + 1:]
            wins = alice_wins(after) if "?" in after else sum(map(int, after[:half])) != sum(map(int, after[half:]))
            if wins == alice_turn:
                break
        # With no winning move for this player, the last one tried says who wins.
        solved[state] = best = wins
        return best

    return alice_wins(num)
