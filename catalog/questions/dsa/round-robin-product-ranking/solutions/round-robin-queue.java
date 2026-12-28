class Solution {
    public int[] roundRobinRanking(int[][] companies) {
        int n = companies.length;
        int[][] lists = new int[n][];
        int[] taken = new int[n];
        int total = 0;
        ArrayDeque<Integer> turns = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            lists[i] = companies[i].clone();
            Arrays.sort(lists[i]); // lowest first, so read each list from its end
            total += lists[i].length;
            if (lists[i].length > 0) turns.add(i);
        }
        int[] out = new int[total];
        int k = 0;
        while (!turns.isEmpty()) {
            int i = turns.poll();
            int place = taken[i];
            int product = lists[i][lists[i].length - 1 - place];
            out[k++] = product;
            taken[i]++;
            if (taken[i] < lists[i].length) turns.add(i);
        }
        return out;
    }
}
