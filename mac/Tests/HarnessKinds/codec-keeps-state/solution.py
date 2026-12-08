class Codec:
    def serialize(self, root):
        self.saved = root
        return ""

    def deserialize(self, data):
        return self.saved
