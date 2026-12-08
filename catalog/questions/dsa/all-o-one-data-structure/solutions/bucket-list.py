class Bucket:
    def __init__(self, count: int):
        self.count = count
        self.keys: set[str] = set()
        self.prev: "Bucket | None" = None
        self.next: "Bucket | None" = None


class AllOne:
    def __init__(self):
        # Buckets run in ascending count order, between two sentinels.
        self.head = Bucket(0)
        self.tail = Bucket(-1)
        self.head.next = self.tail
        self.tail.prev = self.head
        self.where: dict[str, Bucket] = {}  # key -> the bucket holding it

    def _link_after(self, prev: Bucket, count: int) -> Bucket:
        node = Bucket(count)
        node.prev = prev
        node.next = prev.next
        prev.next.prev = node
        prev.next = node
        return node

    def _unlink(self, node: Bucket) -> None:
        node.prev.next = node.next
        node.next.prev = node.prev

    def inc(self, key: str) -> None:
        node = self.where.get(key, self.head)
        target = node.next
        if target.count != node.count + 1:
            target = self._link_after(node, node.count + 1)
        target.keys.add(key)
        self.where[key] = target
        if node is not self.head:
            node.keys.discard(key)
            if not node.keys:
                self._unlink(node)

    def dec(self, key: str) -> None:
        node = self.where[key]
        if node.count == 1:
            del self.where[key]
        else:
            target = node.prev
            if target.count != node.count - 1:
                target = self._link_after(target, node.count - 1)
            target.keys.add(key)
            self.where[key] = target
        node.keys.discard(key)
        if not node.keys:
            self._unlink(node)

    def get_max_key(self) -> str:
        node = self.tail.prev
        return "" if node is self.head else next(iter(node.keys))

    def get_min_key(self) -> str:
        node = self.head.next
        return "" if node is self.tail else next(iter(node.keys))
