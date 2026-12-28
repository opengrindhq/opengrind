class Solution {
    public String smallestBinaryMultiple(int n) {
        int start = 1 % n;
        int[] parent = new int[n];
        char[] digit = new char[n];
        boolean[] seen = new boolean[n];
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        seen[start] = true;
        parent[start] = -1;
        digit[start] = '1';
        queue.add(start);
        while (!seen[0]) {
            int r = queue.poll();
            for (int d = 0; d <= 1; d++) {
                int value = 10 * r + d;
                int nr = value % n;
                if (!seen[nr]) {
                    seen[nr] = true;
                    parent[nr] = r;
                    digit[nr] = (char) ('0' + d);
                    queue.add(nr);
                }
            }
        }
        StringBuilder sb = new StringBuilder();
        for (int r = 0; r != -1; r = parent[r]) {
            sb.append(digit[r]);
        }
        return sb.reverse().toString();
    }
}
