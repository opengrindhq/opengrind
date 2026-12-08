class Solution {
    public String rearrangeString(String s, int k) {
        if (k <= 1) return s;
        int[] count = new int[26];
        for (char ch : s.toCharArray()) count[ch - 'a']++;
        // Each entry is {copies left, letter}: most copies first, then the smaller letter.
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> x[0] != y[0] ? y[0] - x[0] : x[1] - y[1]);
        for (int c = 0; c < 26; c++) {
            if (count[c] > 0) heap.offer(new int[]{count[c], c});
        }
        // Letters just placed, each with the copies it has left, waiting until k - 1 others go in.
        ArrayDeque<int[]> cooling = new ArrayDeque<>();
        StringBuilder out = new StringBuilder();
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            out.append((char) ('a' + top[1]));
            cooling.offer(new int[]{top[0] - 1, top[1]});
            if (cooling.size() == k) {
                int[] released = cooling.poll();
                if (released[0] > 0) heap.offer(released);
            }
        }
        return out.length() == s.length() ? out.toString() : "";
    }
}
