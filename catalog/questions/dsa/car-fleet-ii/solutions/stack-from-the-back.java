class Solution {
    public double[] getCollisionTimes(int[][] cars) {
        int n = cars.length;
        double[] answer = new double[n];
        Arrays.fill(answer, -1.0);
        Deque<Integer> stack = new ArrayDeque<>();  // cars ahead still worth asking, nearest on top
        for (int i = n - 1; i >= 0; i--) {
            int position = cars[i][0], speed = cars[i][1];
            while (!stack.isEmpty()) {
                int j = stack.peek();
                int gap = cars[j][0] - position;
                int faster = speed - cars[j][1];
                if (faster > 0) {
                    double t = (double) gap / faster;
                    if (answer[j] < 0 || t <= answer[j]) {
                        answer[i] = t;
                        break;
                    }
                }
                // Car i never reaches car j, or car j has joined another car by then.
                stack.pop();
            }
            stack.push(i);
        }
        return answer;
    }
}
