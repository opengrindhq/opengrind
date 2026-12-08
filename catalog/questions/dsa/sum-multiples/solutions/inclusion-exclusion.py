def sum_of_multiples(n: int) -> int:
    def part(k: int) -> int:
        # The multiples of k up to n are k, 2k, ... mk, where m is n // k. Their sum is k * (1 + ... + m).
        m = n // k
        return k * m * (m + 1) // 2
    return part(3) + part(5) + part(7) - part(15) - part(21) - part(35) + part(105)
