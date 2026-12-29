class Solution {
    public int minPieces(String s, int frame) {
        int n = s.length();
        final int INF = 1000000000;
        int[] best = new int[n + 1]; // best[i]: the fewest pieces that cover the first i characters
        Arrays.fill(best, INF);
        best[0] = 0;
        ArrayDeque<Integer> waiting = new ArrayDeque<>(); // allowed starts still worth using, fewest pieces at the front
        int latest = -1; // the latest allowed start: where the last equal pair begins
        int joined = -1; // the last start that has joined the deque
        for (int i = 1; i <= n; i++) {
            int last = i - 1; // the piece's last character
            if (last >= 1 && s.charAt(last - 1) == s.charAt(last)) latest = last - 1;
            while (joined < latest) {
                joined++;
                // The back needs as many pieces or more, and goes out of reach sooner.
                while (!waiting.isEmpty() && best[waiting.peekLast()] >= best[joined]) waiting.pollLast();
                waiting.addLast(joined);
            }
            int earliest = Math.max(0, i - frame); // any earlier start makes the piece too long
            while (!waiting.isEmpty() && waiting.peekFirst() < earliest) waiting.pollFirst();
            if (!waiting.isEmpty()) {
                int source = waiting.peekFirst(); // the front needs the fewest pieces
                best[i] = best[source] + 1;
            }
        }
        return best[n] >= INF ? -1 : best[n];
    }
}
