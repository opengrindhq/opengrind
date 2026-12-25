def kth_largest_number(nums: list[str], k: int) -> str:
    # A longer digit string is a larger number, and equal lengths compare like text.
    def rank(text: str) -> tuple[int, str]:
        length = len(text)
        return (length, text)

    ordered = sorted(nums, key=rank, reverse=True)
    return ordered[k - 1]
