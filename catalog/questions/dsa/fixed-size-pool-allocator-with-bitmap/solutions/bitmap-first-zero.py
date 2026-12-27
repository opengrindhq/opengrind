class PoolAllocator:
    def __init__(self) -> None:
        self.bits = 0  # bit r is 1 while row r is in use

    def my_malloc(self) -> int:
        before = self.bits
        for row in range(32):
            shifted = before >> row
            used = shifted & 1
            if used == 0:
                mask = 1 << row
                after = before | mask
                self.bits = after
                return row
        return -1

    def my_free(self, row: int) -> bool:
        before = self.bits
        shifted = before >> row
        used = shifted & 1
        if used == 0:
            return False
        mask = ~(1 << row)
        after = before & mask
        self.bits = after
        return True
