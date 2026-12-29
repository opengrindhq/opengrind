class Solution {
    public int[] mergeNeighbours(int[] nums) {
        int[] stack = new int[nums.length];
        int size = 0;
        for (int num : nums) {
            int value = num;
            while (size > 0) {
                int top = stack[size - 1];
                int shared = gcd(top, value);
                if (shared == 1) break;
                value = top / shared * value;
                size--;
            }
            stack[size++] = value;
        }
        return Arrays.copyOf(stack, size);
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
