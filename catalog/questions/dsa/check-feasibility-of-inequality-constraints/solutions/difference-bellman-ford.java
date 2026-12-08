class Solution {
    public boolean checkConstraints(String[] constraints) {
        final int zero = 26, scale = 30;
        List<int[]> edges = new ArrayList<>();
        for (String text : constraints) {
            String[] parts = text.split(" ");
            int x = parts[0].charAt(0) - 'a';
            String op = parts[1];
            String right = parts[2];
            int y = zero, k = 0;
            if (right.charAt(0) >= 'a' && right.charAt(0) <= 'z') {
                y = right.charAt(0) - 'a';
            } else {
                k = Integer.parseInt(right);
            }
            int a, b, c;
            boolean strict;
            if (op.equals("<")) { a = x; b = y; c = k; strict = true; }
            else if (op.equals("<=")) { a = x; b = y; c = k; strict = false; }
            else if (op.equals(">")) { a = y; b = x; c = -k; strict = true; }
            else { a = y; b = x; c = -k; strict = false; }
            edges.add(new int[]{b, a, scale * c - (strict ? 1 : 0)});
        }
        int[] dist = new int[27];
        for (int pass = 0; pass < 28; pass++) {
            boolean changed = false;
            for (int[] e : edges) {
                if (dist[e[0]] + e[2] < dist[e[1]]) {
                    dist[e[1]] = dist[e[0]] + e[2];
                    changed = true;
                }
            }
            if (!changed) return true;
        }
        return false;
    }
}
