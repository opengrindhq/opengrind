def generate_binary_numbers(n: int) -> list[str]:
    return [bin(i)[2:] for i in range(1, n + 1)]
