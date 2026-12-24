class Solution {
    private int[] out;
    private int count;

    public int[] lexicalOrder(int n) {
        out = new int[n];
        count = 0;
        for (int first = 1; first <= Math.min(9, n); first++) visit(first, n);
        return out;
    }

    private void visit(int number, int n) {
        out[count++] = number;
        for (int digit = 0; digit < 10; digit++) {
            int child = number * 10 + digit;
            if (child > n) break;
            visit(child, n);
        }
    }
}
