class CidrIterator:
    # Wrong on purpose: counts up from the given address without clearing its host bits.
    def __init__(self, block: str):
        ip, prefix = block.split('/')
        base = 0
        for octet in ip.split('.'):
            base = base * 256 + int(octet)
        self.cur = base
        self.end = base + (1 << (32 - int(prefix)))

    def has_next(self) -> bool:
        return self.cur < self.end

    def next(self) -> str:
        v = self.cur
        self.cur += 1
        return f'{v >> 24}.{(v >> 16) & 255}.{(v >> 8) & 255}.{v & 255}'
