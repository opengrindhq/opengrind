class Solution {
    public int maxWeight(int[] weights) {
        int n = weights.length;
        int[] best = weights.clone();
        for (int i = 0; i < n; i++)
            for (int j = 0; j < i; j++)
                if (weights[j] < weights[i])
                    best[i] = Math.max(best[i], best[j] + weights[i]);
        int answer = 0;
        for (int b : best) answer = Math.max(answer, b);
        return answer;
    }
}
