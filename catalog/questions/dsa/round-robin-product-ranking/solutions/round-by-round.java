class Solution {
    public int[] roundRobinRanking(int[][] companies) {
        int n = companies.length;
        int[][] lists = new int[n][];
        int longest = 0;
        for (int i = 0; i < n; i++) {
            lists[i] = companies[i].clone();
            Arrays.sort(lists[i]); // lowest first, so read each list from its end
            longest = Math.max(longest, lists[i].length);
        }
        List<Integer> out = new ArrayList<>();
        for (int place = 0; place < longest; place++) {
            List<Integer> thisRound = new ArrayList<>();
            for (int[] c : lists) {
                if (place < c.length) thisRound.add(c[c.length - 1 - place]);
            }
            out.addAll(thisRound);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
