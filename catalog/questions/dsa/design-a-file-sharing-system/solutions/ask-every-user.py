class FileSharing:
    def __init__(self, m):
        self.owned = {}  # user ID -> the chunks that user owns

    def join(self, owned_chunks):
        user_id = 1
        while user_id in self.owned:
            user_id += 1
        self.owned[user_id] = set(owned_chunks)
        return user_id

    def leave(self, user_id):
        self.owned.pop(user_id)

    def request(self, user_id, chunk_id):
        # Read the owners before adding the user who asks.
        holders = []
        for user in self.owned:
            if chunk_id in self.owned[user]:
                holders.append(user)
        holders.sort()
        if holders:
            self.owned[user_id].add(chunk_id)
        return holders
