class Solution {
    public int mctFromLeafValues(int[] arr) {
        // 1000 is larger than any leaf, so it never gets joined.
        int[] waiting = new int[arr.length + 1];
        int top = 0;
        waiting[top++] = 1000;
        int result = 0;
        for (int a : arr) {
            while (waiting[top - 1] <= a) {
                int mid = waiting[--top];
                result += mid * Math.min(waiting[top - 1], a);
            }
            waiting[top++] = a;
        }
        while (top > 2) {
            result += waiting[top - 1] * waiting[top - 2];
            top--;
        }
        return result;
    }
}
