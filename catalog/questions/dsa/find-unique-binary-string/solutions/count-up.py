def find_different_binary_string(nums: list[str]) -> str:
    taken = set(nums)
    n = len(nums)
    for value in range(n + 1):
        candidate = format(value, f"0{n}b")
        if candidate not in taken:
            return candidate
