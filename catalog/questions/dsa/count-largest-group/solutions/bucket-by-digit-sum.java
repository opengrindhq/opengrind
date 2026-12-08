class Solution {
    public int countLargestGroup(int n) {
        int[] sizes = new int[40];
        for (int x = 1; x <= n; x++) {
            int total = 0;
            for (int rest = x; rest > 0; rest /= 10) total += rest % 10;
            sizes[total]++;
        }
        int largest = 0;
        for (int size : sizes) largest = Math.max(largest, size);
        int count = 0;
        for (int size : sizes) {
            if (size == largest) count++;
        }
        return count;
    }
}
