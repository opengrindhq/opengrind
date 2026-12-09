class OnceWrapper:
    def __init__(self):
        self.ran = False

    def call(self, args):
        if self.ran:
            return []
        self.ran = True
        return [sum(args)]
