def knight_dialer(n: int) -> int:
    MOD = 10**9 + 7
    # The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
    moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]]
    ways = [1] * 10  # how many numbers end on each digit: one each at length 1
    for jump in range(1, n):
        after = [0] * 10
        for digit in range(10):
            after[digit] = sum(ways[source] for source in moves[digit]) % MOD
        ways = after
    total = sum(ways) % MOD
    return total
