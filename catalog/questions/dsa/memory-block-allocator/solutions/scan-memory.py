class Allocator:
    def __init__(self, n):
        self.owner = [0] * n  # 0 means the unit is free; owner ids start at 1

    def allocate(self, size, m_id):
        run = 0
        for i, owner in enumerate(self.owner):
            run = run + 1 if owner == 0 else 0
            if run == size:
                start = i - size + 1
                for j in range(start, i + 1):
                    self.owner[j] = m_id
                return start
        return -1

    def free_memory(self, m_id):
        freed = 0
        for i, owner in enumerate(self.owner):
            if owner == m_id:
                self.owner[i] = 0
                freed += 1
        return freed
