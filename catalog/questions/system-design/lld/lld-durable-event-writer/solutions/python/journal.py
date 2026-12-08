from acks import AckQueue
from disk import Disk


class LogScan:
    """Reads records from the start of the disk and stops at the first one that is not good."""

    def __init__(self, codec, data):
        self.payloads = []
        pos = 0
        frame = codec.decode(data, pos)
        while frame is not None:
            self.payloads.append(frame.payload)
            pos = frame.end
            frame = codec.decode(data, pos)
        self.end = pos


class Journal:
    """Owns the buffer, the disk and the waiting callers, and keeps durable before acknowledged."""

    def __init__(self, codec):
        self.codec = codec
        self.disk = Disk()
        self.acks = AckQueue()
        self.pending = []
        self.durable = 0
        self.batch = 0
        self.down = False

    def append(self, thread, payload):
        if self.down or not payload:
            return -1
        self.pending.append(payload)
        seq = self.durable + len(self.pending)
        self.acks.wait_for(thread, seq)
        if self.batch > 0 and len(self.pending) >= self.batch:
            self.sync()
        return seq

    def sync(self):
        if self.down or not self.pending:
            return 0
        self.disk.write("".join(self.codec.encode(p) for p in self.pending))
        count = len(self.pending)
        self.durable += count
        self.pending.clear()
        self.acks.release(self.durable)
        return count

    def durable_count(self):
        return self.durable

    def read_log(self):
        return LogScan(self.codec, self.disk.read()).payloads

    def crash(self, torn_chars):
        if self.down:
            return
        self.down = True
        if torn_chars > 0 and self.pending:
            record = self.codec.encode(self.pending[0])
            self.disk.write(record[:min(torn_chars, len(record) - 1)])
        self.pending.clear()
        self.acks.drop()

    def recover(self):
        scan = LogScan(self.codec, self.disk.read())
        self.disk.truncate(scan.end)
        self.pending.clear()
        self.acks.drop()
        self.durable = len(scan.payloads)
        self.down = False
        return scan.payloads

    def damage(self, index):
        return self.disk.damage(index)

    def set_batch(self, size):
        self.batch = size

    def take_acks(self):
        return self.acks.take()
