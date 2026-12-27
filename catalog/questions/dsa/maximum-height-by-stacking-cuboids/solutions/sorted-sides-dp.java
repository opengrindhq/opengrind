class Solution {
    public int maxHeight(int[][] cuboids) {
        int n = cuboids.length;
        // Sorting each box's sides makes every turn of a box one fixed triple, smallest side first.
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
        int[] best = new int[n]; // best[i]: the tallest stack with boxes[i] on top
        int answer = 0;
        for (int i = 0; i < n; i++) {
            int a = boxes[i][0], b = boxes[i][1], c = boxes[i][2];
            int under = 0; // the tallest stack that can hold this box
            for (int j = 0; j < i; j++) {
                if (boxes[j][0] >= a && boxes[j][1] >= b && boxes[j][2] >= c) {
                    under = Math.max(under, best[j]);
                }
            }
            int height = under + c;
            best[i] = height;
            answer = Math.max(answer, height);
        }
        return answer;
    }
}
