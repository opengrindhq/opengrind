class History:
    """Runs commands on the canvas and keeps what can be undone and what can be redone."""

    def __init__(self, canvas):
        self.canvas = canvas
        self.done = []
        self.undone = []

    def run(self, command):
        command.apply(self.canvas)
        self.done.append(command)
        self.undone.clear()

    def undo(self):
        if not self.done:
            return False
        command = self.done.pop()
        command.revert(self.canvas)
        self.undone.append(command)
        return True

    def redo(self):
        if not self.undone:
            return False
        command = self.undone.pop()
        command.apply(self.canvas)
        self.done.append(command)
        return True
