class RoundRobinLoadBalancer {
    constructor(servers) {
        this.servers = [...servers];
        this.pos = 0;
    }

    next() {
        const server = this.servers[this.pos];
        this.pos = (this.pos + 1) % this.servers.length;
        return server;
    }

    add(server) {
        this.servers.push(server);
    }

    remove(server) {
        const i = this.servers.indexOf(server);
        this.servers.splice(i, 1);
        if (i < this.pos) this.pos--;
        this.pos %= this.servers.length;
    }
}
