class CidrIterator:
    # Wrong on purpose: counts up from the given address without clearing its host bits.
    def __init__(self, block: str):
        ip, prefix = block.split('/')
        octets = list(map(int, ip.split('.')))
        base = 0
        for i in range(4):
            base = base * 256 + octets[i]
        size = 1 << (32 - int(prefix))
        self.cur = base
        self.end = base + size

    def has_next(self) -> bool:
        return self.cur < self.end

    def next(self) -> str:
        address = self.cur
        self.cur += 1
        octets = [address >> 24, (address >> 16) & 255, (address >> 8) & 255, address & 255]
        return '.'.join(map(str, octets))
