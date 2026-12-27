class CidrIterator:
    def __init__(self, block: str):
        ip, prefix = block.split('/')
        octets = list(map(int, ip.split('.')))
        base = 0
        for i in range(4):
            base = base * 256 + octets[i]  # each octet is the next 8 bits
        host_bits = 32 - int(prefix)
        size = 1 << host_bits
        mask = (1 << 32) - size  # a 1 for each fixed bit, then a 0 for each host bit
        first = base & mask  # every host bit is now 0
        self.cur = first
        self.end = first + size  # one past the last address

    def has_next(self) -> bool:
        return self.cur < self.end

    def next(self) -> str:
        address = self.cur
        self.cur += 1
        octets = [address >> 24, (address >> 16) & 255, (address >> 8) & 255, address & 255]
        return '.'.join(map(str, octets))
