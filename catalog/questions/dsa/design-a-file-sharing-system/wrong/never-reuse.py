class FileSharing:
    # Wrong on purpose: a freed ID is never handed out again.
    def __init__(self, m):
        self.next_id = 1
        self.owned = {}
        self.owners = {}

    def join(self, owned_chunks):
        user_id = self.next_id
        self.next_id += 1
        self.owned[user_id] = set(owned_chunks)
        for chunk in owned_chunks:
            self.owners.setdefault(chunk, set()).add(user_id)
        return user_id

    def leave(self, user_id):
        for chunk in self.owned.pop(user_id):
            self.owners[chunk].discard(user_id)

    def request(self, user_id, chunk_id):
        holders = sorted(self.owners.get(chunk_id, ()))
        if holders:
            self.owned[user_id].add(chunk_id)
            self.owners.setdefault(chunk_id, set()).add(user_id)
        return holders
