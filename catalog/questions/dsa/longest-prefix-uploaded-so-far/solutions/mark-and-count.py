class UploadPrefix:
    def __init__(self, n):
        self.n = n
        self.uploaded = [False] * (n + 2)
        self.prefix = 0  # the answer so far; it never goes back

    def upload(self, video):
        self.uploaded[video] = True

    def longest(self):
        # Only the video just past the prefix can extend it, and each video is passed once.
        while self.prefix < self.n and self.uploaded[self.prefix + 1]:
            self.prefix += 1
        return self.prefix
