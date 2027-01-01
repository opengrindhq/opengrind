def count_winning_sequences(s: str) -> int:
    MOD = 10**9 + 7
    code = {"F": 0, "W": 1, "E": 2}  # each move beats the one before it, going round
    n = len(s)

    def gain(bob: int, alice: int) -> int:
        d = (bob - alice) % 3
        return 1 if d == 1 else (-1 if d == 2 else 0)

    # How many ways to play rounds i, i + 1, ... end with Bob ahead.
    def play(i: int, last: int, lead: int) -> int:
        if i == n:
            return 1 if lead > 0 else 0
        wins = 0
        for move in range(3):
            if move != last:
                wins += play(i + 1, move, lead + gain(move, code[s[i]]))
        return wins % MOD

    answer = play(0, -1, 0)
    return answer
