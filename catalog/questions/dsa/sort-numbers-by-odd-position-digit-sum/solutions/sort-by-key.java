class Solution {
    public int[] sortByOddPositionDigitSum(int[] nums) {
        int n = nums.length;
        for (int i = n / 2 - 1; i >= 0; i--) {
            siftDown(nums, i, n);
        }
        for (int end = n - 1; end > 0; end--) {
            int t = nums[0];
            nums[0] = nums[end];
            nums[end] = t;
            siftDown(nums, 0, end);
        }
        return nums;
    }

    private static boolean less(int a, int b) {
        int scoreA = score(a), scoreB = score(b);
        return scoreA != scoreB ? scoreA < scoreB : a < b;
    }

    private static void siftDown(int[] a, int i, int size) {
        while (true) {
            int largest = i, left = 2 * i + 1, right = left + 1;
            if (left < size && less(a[largest], a[left])) {
                largest = left;
            }
            if (right < size && less(a[largest], a[right])) {
                largest = right;
            }
            if (largest == i) {
                return;
            }
            int t = a[i];
            a[i] = a[largest];
            a[largest] = t;
            i = largest;
        }
    }

    private static int score(int n) {
        String digits = Integer.toString(n);
        int sum = 0;
        for (int i = 0; i < digits.length(); i += 2) {
            sum += digits.charAt(i) - '0';
        }
        return sum;
    }
}
