class RoundRobinLoadBalancer:
    def __init__(self, servers: list[str]):
        self.servers = list(servers)
        self.pos = 0

    def next(self) -> str:
        server = self.servers[self.pos]
        self.pos = (self.pos + 1) % len(self.servers)
        return server

    def add(self, server: str) -> None:
        self.servers.append(server)

    def remove(self, server: str) -> None:
        i = self.servers.index(server)
        del self.servers[i]
        if i < self.pos:
            self.pos -= 1
        self.pos %= len(self.servers)
