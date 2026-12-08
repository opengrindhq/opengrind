class UploadPrefix:
    # Wrong on purpose: the largest video uploaded so far is reported as the answer.
    def __init__(self, n):
        self.largest = 0

    def upload(self, video):
        self.largest = max(self.largest, video)

    def longest(self):
        return self.largest
