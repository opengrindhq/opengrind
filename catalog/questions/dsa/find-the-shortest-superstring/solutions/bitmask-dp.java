class Solution {
    public String shortestSuperstring(String[] words) {
        int n = words.length;
        int[][] ov = new int[n][n];
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                if (i == j) continue;
                // The longest end of words[i] that is also the start of words[j]. A full word never counts.
                String a = words[i], b = words[j];
                for (int k = Math.min(a.length(), b.length()) - 1; k > 0; k--) {
                    if (a.endsWith(b.substring(0, k))) {
                        ov[i][j] = k;
                        break;
                    }
                }
            }
        }

        final int INF = 1_000_000_000;
        int full = (1 << n) - 1;
        // cost[mask][last]: the shortest glued length of the words in mask, ending with word `last`.
        int[][] cost = new int[1 << n][n];
        int[][] prev = new int[1 << n][n];
        for (int[] row : cost) Arrays.fill(row, INF);
        for (int[] row : prev) Arrays.fill(row, -1);
        for (int i = 0; i < n; i++) cost[1 << i][i] = words[i].length();
        for (int mask = 1; mask <= full; mask++) {
            for (int last = 0; last < n; last++) {
                if (((mask >> last) & 1) == 0 || cost[mask][last] == INF) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if (((mask >> nxt) & 1) == 1) continue;
                    int newMask = mask | (1 << nxt);
                    int c = cost[mask][last] + words[nxt].length() - ov[last][nxt];
                    if (c < cost[newMask][nxt]) {
                        cost[newMask][nxt] = c;
                        prev[newMask][nxt] = last;
                    }
                }
            }
        }

        // Walk back from the best last word to get the order, then glue the words in that order.
        int last = 0;
        for (int j = 1; j < n; j++) {
            if (cost[full][j] < cost[full][last]) last = j;
        }
        List<Integer> order = new ArrayList<>();
        int mask = full;
        while (last != -1) {
            order.add(last);
            int before = prev[mask][last];
            mask ^= 1 << last;
            last = before;
        }
        Collections.reverse(order);

        StringBuilder text = new StringBuilder(words[order.get(0)]);
        for (int i = 1; i < order.size(); i++) {
            int a = order.get(i - 1), b = order.get(i);
            text.append(words[b].substring(ov[a][b]));
        }
        return text.toString();
    }
}
