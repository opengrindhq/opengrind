class Solution {
    public int[] roundRobinRanking(int[][] companies) {
        int n = companies.length;
        int[][] lists = new int[n][];
        int total = 0;
        ArrayDeque<Integer> turns = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            lists[i] = companies[i].clone();
            Arrays.sort(lists[i]);
            total += lists[i].length;
            if (lists[i].length > 0) turns.add(i);
        }
        int[] cursor = new int[n];
        for (int i = 0; i < n; i++) cursor[i] = lists[i].length - 1;
        int[] out = new int[total];
        int k = 0;
        while (!turns.isEmpty()) {
            int c = turns.poll();
            out[k++] = lists[c][cursor[c]--];
            if (cursor[c] >= 0) turns.add(c);
        }
        return out;
    }
}
