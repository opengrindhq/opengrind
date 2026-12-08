class RoundRobinLoadBalancer {
    private List<String> servers;
    private int pos;

    public RoundRobinLoadBalancer(List<String> servers) {
        this.servers = new ArrayList<>(servers);
        this.pos = 0;
    }

    public String next() {
        String server = servers.get(pos);
        pos = (pos + 1) % servers.size();
        return server;
    }

    public void add(String server) {
        servers.add(server);
    }

    public void remove(String server) {
        int i = servers.indexOf(server);
        servers.remove(i);
        if (i < pos) pos--;
        pos %= servers.size();
    }
}
