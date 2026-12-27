class FileSharing:
    # Wrong on purpose: the ID freed last is reused first, not the smallest one.
    def __init__(self, m):
        self.next_id = 1    # smallest ID never given out
        self.free_ids = []  # IDs given back and not yet reused, the latest at the end
        self.owned = {}     # user ID -> the chunks that user owns
        self.owners = {}    # chunk -> the users who own it, the same facts the other way round

    def join(self, owned_chunks):
        if self.free_ids:
            user_id = self.free_ids.pop()
        else:
            user_id = self.next_id
            self.next_id += 1
        self.owned[user_id] = set(owned_chunks)
        for chunk in owned_chunks:
            self.owners.setdefault(chunk, set()).add(user_id)
        return user_id

    def leave(self, user_id):
        given_up = self.owned.pop(user_id)
        for chunk in given_up:
            self.owners[chunk].discard(user_id)
        self.free_ids.append(user_id)

    def request(self, user_id, chunk_id):
        # Read the owners before adding the user who asks.
        holders = sorted(self.owners.get(chunk_id, ()))
        if holders:
            self.owned[user_id].add(chunk_id)
            self.owners[chunk_id].add(user_id)
        return holders
