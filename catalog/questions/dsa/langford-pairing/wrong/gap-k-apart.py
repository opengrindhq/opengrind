def langford(n: int) -> list[int]:
    # Wrong on purpose: the two copies of k go k spots apart, not k + 1.
    slots = [0] * (2 * n)

    def place(k: int) -> bool:
        if k == 0:
            return True
        for start in range(2 * n - k):
            second = start + k
            if slots[start] == 0 and slots[second] == 0:
                slots[start] = slots[second] = k
                if place(k - 1):
                    return True
                slots[start] = slots[second] = 0
        return False

    return slots if place(n) else [-1]
