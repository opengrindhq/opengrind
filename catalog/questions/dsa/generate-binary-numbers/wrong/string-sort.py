def generate_binary_numbers(n: int) -> list[str]:
    # Wrong on purpose: sorts the binary forms as text, so 100 comes before 11.
    return sorted(bin(i)[2:] for i in range(1, n + 1))
