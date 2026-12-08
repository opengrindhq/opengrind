def count_vowel_strings(n: int) -> int:
    def extend(length: int, first: int) -> int:
        if length == n:
            return 1
        return sum(extend(length + 1, v) for v in range(first, 5))

    return extend(0, 0)
