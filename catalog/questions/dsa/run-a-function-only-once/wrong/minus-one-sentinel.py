class OnceWrapper:
    def __init__(self):
        self.result = -1  # -1 means the function hasn't run yet

    def call(self, args):
        if self.result != -1:
            return []
        self.result = sum(args)
        return [self.result]
