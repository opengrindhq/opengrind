def count_equal_ends(low: int, high: int) -> int:
    def count_up_to(n: int) -> int:
        if n <= 0:
            return 0
        s = str(n)
        total = 0
        for d in range(1, len(s) + 1):
            bound = s if d == len(s) else '9' * d
            # One count for each first digit, 1 to 9.
            counts = [count_with_ends(bound, d, a) for a in range(1, 10)]
            total += sum(counts)
        return total

    def count_with_ends(bound: str, d: int, a: int) -> int:
        # Strings of d digits, at most bound, that start and end with digit a.
        ways = 0
        for i in range(d):
            top = int(bound[i])
            completions = 10 ** max(0, d - 2 - i)
            if i == 0 or i == d - 1:
                if a < top:
                    ways += completions
                if a != top:
                    return ways
            else:
                ways += top * completions
        return ways + 1

    return count_up_to(high) - count_up_to(low - 1)
