MOD = 10**9 + 7


def count_derangements(n: int) -> int:
    # Zero items have one derangement and one item has none; each step needs only the two counts before it.
    prev2, prev1 = 1, 0
    for k in range(2, n + 1):
        places = k - 1  # item k can take any place but its own
        both = prev1 + prev2
        prev2, prev1 = prev1, places * both % MOD
    return prev1
