class PoolAllocator:
    def __init__(self) -> None:
        self.bits = 0

    def my_malloc(self) -> int:
        for row in range(32):
            if not (self.bits >> row) & 1:
                self.bits |= 1 << row
                return row
        return -1

    def my_free(self, row: int) -> bool:
        if not (self.bits >> row) & 1:
            return False
        self.bits &= ~(1 << row)
        return True
