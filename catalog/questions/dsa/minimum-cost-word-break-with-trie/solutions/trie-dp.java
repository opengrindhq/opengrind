class Solution {
    static class Node {
        Map<Character, Node> next = new HashMap<>();
        int cost = -1; // -1 where no word ends
    }

    public int[] minCostSplit(String s, String[] words, int[] costs) {
        long mod = 1000000007L;
        Node root = new Node();
        for (int w = 0; w < words.length; w++) {
            Node node = root;
            for (char ch : words[w].toCharArray()) {
                node = node.next.computeIfAbsent(ch, k -> new Node());
            }
            node.cost = costs[w];
        }
        int n = s.length();
        long inf = Long.MAX_VALUE / 4;
        // best[i] and ways[i]: the lowest cost of splitting s from i on, and how many splits reach it.
        long[] best = new long[n + 1];
        long[] ways = new long[n + 1];
        Arrays.fill(best, inf);
        best[n] = 0;
        ways[n] = 1;
        for (int i = n - 1; i >= 0; i--) {
            Node node = root;
            for (int j = i; j < n; j++) {
                Node child = node.next.get(s.charAt(j));
                if (child == null) break;
                node = child;
                int cost = node.cost;
                int end = j + 1;
                long rest = best[end];
                if (cost >= 0 && rest != inf) {
                    long total = cost + rest;
                    if (total < best[i]) {
                        best[i] = total;
                        ways[i] = ways[end];
                    } else if (total == best[i]) {
                        ways[i] = (ways[i] + ways[end]) % mod;
                    }
                }
            }
        }
        if (best[0] == inf) return new int[]{-1, 0};
        return new int[]{(int) best[0], (int) ways[0]};
    }
}
