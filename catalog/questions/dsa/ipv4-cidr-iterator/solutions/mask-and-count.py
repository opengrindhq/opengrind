class CidrIterator:
    def __init__(self, block: str):
        ip, prefix = block.split('/')
        base = 0
        for octet in ip.split('.'):
            base = base * 256 + int(octet)
        host_bits = 32 - int(prefix)
        self.cur = base & ~((1 << host_bits) - 1)
        self.end = self.cur + (1 << host_bits)

    def has_next(self) -> bool:
        return self.cur < self.end

    def next(self) -> str:
        v = self.cur
        self.cur += 1
        return f'{v >> 24}.{(v >> 16) & 255}.{(v >> 8) & 255}.{v & 255}'
