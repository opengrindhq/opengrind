class Solution {
    public String smallestStringWithSwaps(String s, int[][] pairs) {
        Set<String> seen = new HashSet<>();
        seen.add(s);
        Deque<String> queue = new ArrayDeque<>();
        queue.add(s);
        String best = s;
        while (!queue.isEmpty()) {
            String cur = queue.poll();
            if (cur.compareTo(best) < 0) best = cur;
            List<String> found = new ArrayList<>(); // strings this one reaches first
            for (int[] p : pairs) {
                int a = p[0], b = p[1];
                char[] chars = cur.toCharArray();
                char held = chars[a];
                chars[a] = chars[b];
                chars[b] = held;
                String nxt = new String(chars);
                if (seen.add(nxt)) {
                    queue.add(nxt);
                    found.add(nxt);
                }
            }
        }
        return best;
    }
}
