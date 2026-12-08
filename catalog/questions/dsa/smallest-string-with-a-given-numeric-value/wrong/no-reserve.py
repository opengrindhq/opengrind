def get_smallest_string(n: int, k: int) -> str:
    # Wrong on purpose: spends as much as it can from the back, forgetting that each earlier letter still needs 1.
    letters = [1] * n
    remaining = k
    for i in range(n - 1, -1, -1):
        value = min(26, remaining)
        letters[i] = max(1, value)
        remaining -= value
    return "".join(chr(ord("a") + value - 1) for value in letters)
