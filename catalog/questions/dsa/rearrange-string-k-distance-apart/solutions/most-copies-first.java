class Solution {
    public String rearrangeString(String s, int k) {
        if (k <= 1) return s;
        int[] left = new int[26];  // copies of each letter still to place
        for (int i = 0; i < s.length(); i++) left[s.charAt(i) - 'a']++;
        // The heap holds the letters that may go next, as {copies left, letter}, most copies left first.
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> x[0] != y[0] ? y[0] - x[0] : x[1] - y[1]);
        for (int c = 0; c < 26; c++) {
            if (left[c] > 0) heap.offer(new int[]{left[c], c});
        }
        // The letters placed last, waiting until k - 1 others have gone in after them.
        ArrayDeque<Integer> cooling = new ArrayDeque<>();
        StringBuilder out = new StringBuilder();
        while (!heap.isEmpty()) {
            int ch = heap.poll()[1];
            out.append((char) ('a' + ch));
            left[ch]--;
            cooling.offer(ch);
            if (cooling.size() == k) {
                int back = cooling.poll();  // its wait is over
                if (left[back] > 0) heap.offer(new int[]{left[back], back});
            }
        }
        return out.length() == s.length() ? out.toString() : "";
    }
}
