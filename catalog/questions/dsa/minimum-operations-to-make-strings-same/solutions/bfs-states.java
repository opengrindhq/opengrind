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
            int d0 = dist.get(cur);
            if (cur.equals(target)) return d0;
            int blank = cur.indexOf('_');
            for (int step : steps) {
                int j = blank + step;
                if (j < 0 || j >= n) continue;
                if ((step == 2 || step == -2) && cur.charAt(blank + step / 2) == cur.charAt(j)) continue;
                char[] s = cur.toCharArray();
                char t = s[blank];
                s[blank] = s[j];
                s[j] = t;
                String nxt = new String(s);
                if (!dist.containsKey(nxt)) {
                    dist.put(nxt, d0 + 1);
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
