def knight_dialer(n: int) -> int:
    MOD = 10**9 + 7
    # The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
    moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]]
    ends_on = [[str(digit)] for digit in range(10)]  # every number so far, kept by its last digit
    for jump in range(1, n):
        longer = [[] for _ in range(10)]
        for digit in range(10):
            for source in moves[digit]:
                for number in ends_on[source]:
                    longer[digit].append(number + str(digit))
        ends_on = longer
    total = sum(len(numbers) for numbers in ends_on)
    return total % MOD
