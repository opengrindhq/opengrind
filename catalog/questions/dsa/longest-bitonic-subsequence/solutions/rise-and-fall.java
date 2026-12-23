import java.util.Arrays;

class Solution {
    public int longestBitonicSubsequence(int[] arr) {
        int n = arr.length;
        int[] rise = new int[n]; // longest strictly rising run ending at each element
        Arrays.fill(rise, 1);
        for (int end = 0; end < n; end++)
            for (int j = 0; j < end; j++)
                if (arr[j] < arr[end]) rise[end] = Math.max(rise[end], rise[j] + 1);
        int[] fall = new int[n]; // longest strictly falling run starting at each element
        Arrays.fill(fall, 1);
        for (int start = n - 1; start >= 0; start--)
            for (int j = start + 1; j < n; j++)
                if (arr[j] < arr[start]) fall[start] = Math.max(fall[start], fall[j] + 1);
        int best = 0;
        for (int top = 0; top < n; top++) {
            int length = rise[top] + fall[top] - 1; // the top is counted in both runs
            best = Math.max(best, length);
        }
        return best;
    }
}
