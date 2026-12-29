class Solution {
    public int countSturdyWalls(int height, int width, int[] bricks) {
        long mod = 1000000007L;
        // One number for each way to fill a row: bit p is set when two bricks meet p units from the left.
        List<Integer> rows = new ArrayList<>();
        build(0, 0, width, bricks, rows);
        int n = rows.size();
        // ways[i] counts the sturdy walls of the current height whose top row is rows[i].
        long[] ways = new long[n];
        Arrays.fill(ways, 1);
        for (int tall = 2; tall <= height; tall++) {
            long[] taller = new long[n];
            for (int top = 0; top < n; top++) {
                long count = 0;
                for (int under = 0; under < n; under++) {
                    // The rows that share no joint with this one may lie right under it.
                    if ((rows.get(under) & rows.get(top)) == 0) {
                        count = (count + ways[under]) % mod;
                    }
                }
                taller[top] = count;
            }
            ways = taller;
        }
        long total = 0;
        for (long w : ways) {
            total = (total + w) % mod;
        }
        return (int) total;
    }

    private static void build(int pos, int joints, int width, int[] bricks, List<Integer> rows) {
        if (pos == width) {
            rows.add(joints);
            return;
        }
        for (int brick : bricks) {
            int nxt = pos + brick;
            if (nxt <= width) {
                // The right end of the row is not a joint.
                int jointBit = nxt < width ? (1 << nxt) : 0;
                build(nxt, joints | jointBit, width, bricks, rows);
            }
        }
    }
}
