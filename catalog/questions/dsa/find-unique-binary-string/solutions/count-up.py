def find_different_binary_string(nums: list[str]) -> str:
    n = len(nums)
    taken = set(nums)
    # Only n strings are taken, so one of these n + 1 candidates is free.
    for value in range(n + 1):
        candidate = format(value, f"0{n}b")
        if candidate not in taken:
            return candidate
