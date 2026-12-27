class RoundRobinLoadBalancer:
    def __init__(self, servers: list[str]):
        self.servers = list(servers)
        self.pos = 0  # the place of the server whose turn is next

    def next(self) -> str:
        server = self.servers[self.pos]
        self.pos = (self.pos + 1) % len(self.servers)  # after the last place comes 0
        return server

    def add(self, server: str) -> None:
        self.servers.append(server)

    def remove(self, server: str) -> None:
        i = self.servers.index(server)
        del self.servers[i]
        # Every server after place i is now one place to the left.
        if i < self.pos:
            self.pos -= 1  # the server due next was one of them, so follow it
        self.pos %= len(self.servers)  # the last server was due and has gone: back to 0
