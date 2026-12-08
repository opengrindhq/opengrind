class Solution {
    static class Node {
        Map<Character, Node> next = new HashMap<>();
        int cost = -1;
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
        long[] best = new long[n + 1];
        long[] ways = new long[n + 1];
        Arrays.fill(best, inf);
        best[n] = 0;
        ways[n] = 1;
        for (int i = n - 1; i >= 0; i--) {
            Node node = root;
            for (int j = i; j < n; j++) {
                node = node.next.get(s.charAt(j));
                if (node == null) break;
                if (node.cost >= 0 && best[j + 1] != inf) {
                    long cand = node.cost + best[j + 1];
                    if (cand < best[i]) {
                        best[i] = cand;
                        ways[i] = ways[j + 1];
                    } else if (cand == best[i]) {
                        ways[i] = (ways[i] + ways[j + 1]) % mod;
                    }
                }
            }
        }
        if (best[0] == inf) return new int[]{-1, 0};
        return new int[]{(int) best[0], (int) ways[0]};
    }
}
