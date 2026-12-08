class Solution {
    public int maxHeight(int[][] cuboids) {
        int n = cuboids.length;
        int[][] boxes = new int[n][];
        for (int i = 0; i < n; i++) {
            boxes[i] = cuboids[i].clone();
            Arrays.sort(boxes[i]);
        }
        Arrays.sort(boxes, (x, y) -> {
            for (int k = 0; k < 3; k++) {
                if (x[k] != y[k]) return Integer.compare(y[k], x[k]);
            }
            return 0;
        });
        int[] best = new int[n];
        int answer = 0;
        for (int i = 0; i < n; i++) {
            int under = 0;
            for (int j = 0; j < i; j++) {
                if (boxes[j][0] >= boxes[i][0] && boxes[j][1] >= boxes[i][1] && boxes[j][2] >= boxes[i][2]) {
                    under = Math.max(under, best[j]);
                }
            }
            best[i] = under + boxes[i][2];
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
