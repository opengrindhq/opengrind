class Solution {
    public int[] deleteMiddleElement(int[] stack) {
        int mid = (stack.length - 1) / 2;
        int[] result = new int[stack.length - 1];
        for (int i = 0, j = 0; i < stack.length; i++) {
            if (i != mid) {
                result[j++] = stack[i];
            }
        }
        return result;
    }
}
