class PoolAllocator:
    # Wrong on purpose: the scan stops before row 31, so the last row is never handed out.
    def __init__(self) -> None:
        self.bits = 0

    def my_malloc(self) -> int:
        for row in range(31):
            if not (self.bits >> row) & 1:
                self.bits |= 1 << row
                return row
        return -1

    def my_free(self, row: int) -> bool:
        if not (self.bits >> row) & 1:
            return False
        self.bits &= ~(1 << row)
        return True
