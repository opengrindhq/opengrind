class UploadPrefix:
    def __init__(self, n):
        self.n = n
        self.uploaded = set()

    def upload(self, video):
        self.uploaded.add(video)

    def longest(self):
        i = 0
        while i < self.n and (i + 1) in self.uploaded:
            i += 1
        return i
