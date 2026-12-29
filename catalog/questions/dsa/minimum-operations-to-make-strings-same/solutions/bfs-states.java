class Solution {
    public int minOperations(String initial, String target) {
        char[] x = initial.toCharArray(), y = target.toCharArray();
        Arrays.sort(x);
        Arrays.sort(y);
        if (!Arrays.equals(x, y)) return -1;
        int n = initial.length();
        Map<String, Integer> dist = new HashMap<>();
        Deque<String> queue = new ArrayDeque<>();
        dist.put(initial, 0);
        queue.add(initial);
        int[] steps = {-2, -1, 1, 2};
        while (!queue.isEmpty()) {
            String cur = queue.poll();
            int moves = dist.get(cur);
            if (cur.equals(target)) return moves;
            int farther = moves + 1;  // what a new string costs when reached from here
            int blank = cur.indexOf('_');
            for (int step : steps) {
                int j = blank + step;
                if (j < 0 || j >= n) continue;
                char land = cur.charAt(j);
                if (Math.abs(step) == 2) {
                    char over = cur.charAt(blank + step / 2);
                    if (over == land) continue;  // a jump needs two different letters
                }
                char[] s = cur.toCharArray();
                s[blank] = land;
                s[j] = '_';
                String nxt = new String(s);
                if (!dist.containsKey(nxt)) {
                    dist.put(nxt, farther);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
