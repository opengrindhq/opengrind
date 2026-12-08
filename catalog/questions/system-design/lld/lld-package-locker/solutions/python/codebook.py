class CodeBook:
    """Issues codes and says which ticket each working code opens."""

    def __init__(self):
        self.by_code = {}
        self.next = 1001

    def issue(self, ticket):
        ticket.code = str(self.next)
        self.next += 1
        self.by_code[ticket.code] = ticket

    def lookup(self, code):
        return self.by_code.get(code)

    def revoke(self, ticket):
        self.by_code.pop(ticket.code, None)
