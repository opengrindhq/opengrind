import java.util.Arrays;

class Solution {
    public int maxFrequencyScore(int[] nums, long k) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        long[] prefix = new long[n + 1];  // prefix[i] is the sum of the first i values
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + a[i];
        int best = 0, left = 0;
        for (int right = 0; right < n; right++) {
            int size;
            while (true) {
                // moving every value in a[left..right] to the middle one is the cheapest way to equalise them
                size = right - left + 1;
                int mid = (left + right) / 2;
                long target = a[mid];
                int before = mid - left;
                int after = right - mid;
                // what the values before and after the middle add up to
                long low = prefix[mid] - prefix[left];
                long high = prefix[right + 1] - prefix[mid + 1];
                long up = target * before - low;
                long down = high - target * after;
                long cost = up + down;
                if (cost <= k) break;
                left++;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
