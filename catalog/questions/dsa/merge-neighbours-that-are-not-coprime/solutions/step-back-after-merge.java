class Solution {
    public int[] mergeNeighbours(int[] nums) {
        int[] items = nums.clone();
        int size = items.length;
        int i = 0;
        while (i < size - 1) {
            int left = items[i], right = items[i + 1];
            int shared = gcd(left, right);
            if (shared > 1) {
                int merged = left / shared * right;
                items[i] = merged;
                System.arraycopy(items, i + 2, items, i + 1, size - i - 2);
                size--;
                i = Math.max(0, i - 1);
            } else {
                i++;
            }
        }
        return Arrays.copyOf(items, size);
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int next = a % b;
            a = b;
            b = next;
        }
        return a;
    }
}
