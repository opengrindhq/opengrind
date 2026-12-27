class RoundRobinLoadBalancer {
    private List<String> servers;
    private int pos;  // the place of the server whose turn is next

    public RoundRobinLoadBalancer(List<String> servers) {
        this.servers = new ArrayList<>(servers);
        this.pos = 0;
    }

    public String next() {
        String server = servers.get(pos);
        pos = (pos + 1) % servers.size();  // after the last place comes 0
        return server;
    }

    public void add(String server) {
        servers.add(server);
    }

    public void remove(String server) {
        int i = servers.indexOf(server);
        servers.remove(i);
        // Every server after place i is now one place to the left.
        if (i < pos) pos--;      // the server due next was one of them, so follow it
        pos %= servers.size();   // the last server was due and has gone: back to 0
    }
}
