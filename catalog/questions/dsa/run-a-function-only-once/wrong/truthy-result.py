class OnceWrapper:
    def __init__(self):
        self.result = None

    def call(self, args):
        if self.result:
            return []
        self.result = sum(args)
        return [self.result]
