class Solution {
    private boolean[] built;
    private List<Integer> order;
    private long ways;

    public int waysToBuildRooms(int[] prevRoom) {
        final long MOD = 1000000007L;
        built = new boolean[prevRoom.length];
        built[0] = true;
        order = new ArrayList<>();
        order.add(0);
        ways = 0;
        build(prevRoom);
        return (int) (ways % MOD);
    }

    private void build(int[] prevRoom) {
        int n = prevRoom.length;
        if (order.size() == n) {
            long number = ways + 1; // one more finished order
            ways = number;
            return;
        }
        for (int room = 1; room < n; room++) {
            // A room is ready once the room it is joined to is built.
            if (!built[room] && built[prevRoom[room]]) {
                built[room] = true;
                order.add(room);
                build(prevRoom);
                order.remove(order.size() - 1);
                built[room] = false;
            }
        }
    }
}
