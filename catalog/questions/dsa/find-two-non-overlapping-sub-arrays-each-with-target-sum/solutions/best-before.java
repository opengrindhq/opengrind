class Solution {
    public int minSumOfLengths(int[] arr, int target) {
        final int INF = 1000000000;
        int n = arr.length;

        // shortest[i]: the shortest target-sum subarray that ends at or before index i
        int[] shortest = new int[n];
        int best = INF;
        int left = 0;
        long window = 0;
        for (int right = 0; right < n; right++) {
            window += arr[right];
            while (window > target) {
                window -= arr[left];
                left++;
            }
            if (window == target) best = Math.min(best, right - left + 1);
            shortest[right] = best;
        }

        int answer = INF;
        left = 0;
        window = 0;
        for (int right = 0; right < n; right++) {
            window += arr[right];
            while (window > target) {
                window -= arr[left];
                left++;
            }
            if (window == target && left > 0 && shortest[left - 1] < INF) {
                answer = Math.min(answer, (right - left + 1) + shortest[left - 1]);
            }
        }
        return answer >= INF ? -1 : answer;
    }
}
