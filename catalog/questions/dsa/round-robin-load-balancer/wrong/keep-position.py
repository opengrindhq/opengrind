class RoundRobinLoadBalancer:
    # Wrong on purpose: removing a server leaves the position where it was.
    def __init__(self, servers: list[str]):
        self.servers = list(servers)
        self.pos = 0

    def next(self) -> str:
        server = self.servers[self.pos % len(self.servers)]
        self.pos += 1
        return server

    def add(self, server: str) -> None:
        self.servers.append(server)

    def remove(self, server: str) -> None:
        self.servers.remove(server)
