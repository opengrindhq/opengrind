def combination_sum3(k: int, n: int) -> list[list[int]]:
    result: list[list[int]] = []
    chosen: list[int] = []

    def extend(start: int, remaining: int) -> None:
        if len(chosen) == k:
            if remaining == 0:
                result.append(chosen.copy())
            return
        for digit in range(start, 10):
            if digit > remaining:
                break
            chosen.append(digit)
            extend(digit + 1, remaining - digit)
            chosen.pop()

    extend(1, n)
    return result
