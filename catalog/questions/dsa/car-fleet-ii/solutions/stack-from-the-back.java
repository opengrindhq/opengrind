class Solution {
    public double[] getCollisionTimes(int[][] cars) {
        int n = cars.length;
        double[] answer = new double[n];
        Arrays.fill(answer, -1.0);
        Deque<Integer> stack = new ArrayDeque<>();
        for (int i = n - 1; i >= 0; i--) {
            long p = cars[i][0], s = cars[i][1];
            while (!stack.isEmpty()) {
                int j = stack.peek();
                long pj = cars[j][0], sj = cars[j][1];
                if (s <= sj) {
                    stack.pop();
                    continue;
                }
                double t = (double) (pj - p) / (double) (s - sj);
                if (answer[j] < 0 || t <= answer[j]) break;
                stack.pop();
            }
            if (!stack.isEmpty()) {
                int j = stack.peek();
                answer[i] = (double) (cars[j][0] - p) / (double) (s - cars[j][1]);
            }
            stack.push(i);
        }
        return answer;
    }
}
