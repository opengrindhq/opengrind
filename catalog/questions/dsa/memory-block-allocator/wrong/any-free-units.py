class Allocator:
    def __init__(self, n):
        self.owner = [0] * n

    def allocate(self, size, m_id):
        free = [i for i, owner in enumerate(self.owner) if owner == 0]
        if len(free) < size:
            return -1
        for i in free[:size]:
            self.owner[i] = m_id
        return free[0]

    def free_memory(self, m_id):
        freed = 0
        for i, owner in enumerate(self.owner):
            if owner == m_id:
                self.owner[i] = 0
                freed += 1
        return freed
