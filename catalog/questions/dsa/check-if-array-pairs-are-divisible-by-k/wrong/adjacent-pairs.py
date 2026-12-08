def can_arrange(arr: list[int], k: int) -> bool:
    # Wrong on purpose: pairs neighbours in the order given and never looks for a better partner.
    for i in range(0, len(arr), 2):
        if (arr[i] + arr[i + 1]) % k != 0:
            return False
    return True
