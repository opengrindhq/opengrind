class Solution {
    public int[] mergeNeighbours(int[] nums) {
        int[] stack = new int[nums.length];
        int size = 0;
        for (int value : nums) {
            while (size > 0 && gcd(stack[size - 1], value) > 1) {
                int top = stack[--size];
                value = top / gcd(top, value) * value;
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
