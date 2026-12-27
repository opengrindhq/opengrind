class RoundRobinLoadBalancer {
    constructor(servers) {
        this.servers = [...servers];
        this.pos = 0;  // the place of the server whose turn is next
    }

    next() {
        const server = this.servers[this.pos];
        this.pos = (this.pos + 1) % this.servers.length;  // after the last place comes 0
        return server;
    }

    add(server) {
        this.servers.push(server);
    }

    remove(server) {
        const i = this.servers.indexOf(server);
        this.servers.splice(i, 1);
        // Every server after place i is now one place to the left.
        if (i < this.pos) this.pos--;       // the server due next was one of them, so follow it
        this.pos %= this.servers.length;    // the last server was due and has gone: back to 0
    }
}
