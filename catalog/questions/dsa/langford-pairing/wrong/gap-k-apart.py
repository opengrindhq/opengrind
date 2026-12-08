def langford(n: int) -> list[int]:
    # Wrong on purpose: the two copies of k are placed k apart, not k + 1 apart.
    slots = [0] * (2 * n)

    def place(k: int) -> bool:
        if k == 0:
            return True
        for start in range(2 * n - k):
            if slots[start] == 0 and slots[start + k] == 0:
                slots[start] = slots[start + k] = k
                if place(k - 1):
                    return True
                slots[start] = slots[start + k] = 0
        return False

    return slots if place(n) else [-1]
