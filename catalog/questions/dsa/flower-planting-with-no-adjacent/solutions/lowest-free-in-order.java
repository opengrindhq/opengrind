class Solution {
    public int[] gardenNoAdj(int n, int[][] paths) {
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i <= n; i++) neighbours.add(new ArrayList<>());
        for (int[] p : paths) {
            neighbours.get(p[0]).add(p[1]);
            neighbours.get(p[1]).add(p[0]);
        }
        int[] answer = new int[n + 1];
        for (int garden = 1; garden <= n; garden++) {
            boolean[] taken = new boolean[5];
            for (int h : neighbours.get(garden)) {
                if (answer[h] != 0) taken[answer[h]] = true;
            }
            for (int t = 1; t <= 4; t++) {
                if (!taken[t]) {
                    answer[garden] = t;
                    break;
                }
            }
        }
        return Arrays.copyOfRange(answer, 1, n + 1);
    }
}
