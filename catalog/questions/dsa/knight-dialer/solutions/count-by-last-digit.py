def knight_dialer(n: int) -> int:
    MOD = 10**9 + 7
    # The digits the knight can jump to from each digit. The jumps go both ways, so the table gives the counts too.
    moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]]
    ways = [1] * 10  # dialed numbers of length 1 that end on each digit
    for _ in range(n - 1):
        ways = [sum(ways[d] for d in moves[digit]) % MOD for digit in range(10)]
    return sum(ways) % MOD
