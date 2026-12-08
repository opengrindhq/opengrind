def fill_cups(amount: list[int]) -> int:
    return max(max(amount), (sum(amount) + 1) // 2)
