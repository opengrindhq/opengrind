class Solution {
    public String alienOrder(String[] words, int k) {
        boolean[][] has = new boolean[k][k];
        int[] indeg = new int[k];
        for (int w = 0; w + 1 < words.length; w++) {
            String a = words[w], b = words[w + 1];
            boolean differs = false;
            for (int i = 0; i < a.length() && i < b.length(); i++) {
                if (a.charAt(i) != b.charAt(i)) {
                    int u = a.charAt(i) - 'a', v = b.charAt(i) - 'a';
                    if (!has[u][v]) {
                        has[u][v] = true;
                        indeg[v]++;
                    }
                    differs = true;
                    break;
                }
            }
            if (!differs && a.length() > b.length()) {
                return "";
            }
        }
        int[] stack = new int[k];
        int top = 0;
        for (int c = 0; c < k; c++) {
            if (indeg[c] == 0) stack[top++] = c;
        }
        StringBuilder out = new StringBuilder();
        while (top > 0) {
            int c = stack[--top];
            out.append((char) ('a' + c));
            for (int d = 0; d < k; d++) {
                if (has[c][d]) {
                    indeg[d]--;
                    if (indeg[d] == 0) stack[top++] = d;
                }
            }
        }
        return out.length() == k ? out.toString() : "";
    }
}
