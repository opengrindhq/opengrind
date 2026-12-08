def knight_dialer(n: int) -> int:
    # Wrong on purpose: the modulus is 10^9, one short of the required 10^9 + 7.
    MOD = 10**9
    moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]]
    ways = [1] * 10
    for _ in range(n - 1):
        ways = [sum(ways[d] for d in moves[digit]) % MOD for digit in range(10)]
    return sum(ways) % MOD
