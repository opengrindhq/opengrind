class Solution {
    private final List<int[]> moves = new ArrayList<>();

    Solution() {
        for (int a = 0; a < 3; a++)
            for (int b = 0; b < 3; b++)
                if (a != b)
                    for (int sa : new int[]{2, -2})
                        for (int sb : new int[]{1, -1}) {
                            int[] d = new int[3];
                            d[a] = sa;
                            d[b] = sb;
                            moves.add(d);
                        }
    }

    public int shortestKnightPath(int size, int[] start, int[] target) {
        if (Arrays.equals(start, target)) return 0;
        int n = size;
        int[] dist = new int[n * n * n];
        Arrays.fill(dist, -1);
        Deque<int[]> q = new ArrayDeque<>();
        dist[(start[0] * n + start[1]) * n + start[2]] = 0;
        q.add(new int[]{start[0], start[1], start[2]});
        while (!q.isEmpty()) {
            int[] cur = q.poll();
            int count = dist[(cur[0] * n + cur[1]) * n + cur[2]] + 1;
            for (int[] m : moves) {
                int x = cur[0] + m[0], y = cur[1] + m[1], z = cur[2] + m[2];
                if (x < 0 || y < 0 || z < 0 || x >= n || y >= n || z >= n) continue;
                int k = (x * n + y) * n + z;
                if (dist[k] != -1) continue;
                dist[k] = count;
                if (x == target[0] && y == target[1] && z == target[2]) return count;
                q.add(new int[]{x, y, z});
            }
        }
        return -1;
    }
}
