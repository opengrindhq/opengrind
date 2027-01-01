from math import gcd


def count_roll_sequences(n: int) -> int:
    MOD = 10**9 + 7
    total = 0
    for first in range(1, 7):
        # every valid sequence that starts with first, each one written as a string of digits
        sequences = [str(first)]
        for length in range(2, n + 1):
            # the new roll w may not match either of the last two rolls, nor share a factor with the last
            sequences = [
                rolls + str(w)
                for rolls in sequences
                for w in range(1, 7)
                if str(w) not in rolls[-2:] and gcd(int(rolls[-1]), w) == 1
            ]
        total += len(sequences)
    return total % MOD
