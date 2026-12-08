def find_kth_bit(n: int, k: int) -> str:
    text = "0"
    for _ in range(n - 1):
        changed_reversed = "".join("1" if bit == "0" else "0" for bit in reversed(text))
        text = text + "1" + changed_reversed
    return text[k - 1]
