class Solution {
    public boolean multiplyOverflows(int a, int b) {
        if (a == 0 || b == 0) return false;
        if (a == -1) return b == Integer.MIN_VALUE;
        if (b == -1) return a == Integer.MIN_VALUE;
        if (a > 0 && b > 0) return a > Integer.MAX_VALUE / b;
        if (a < 0 && b < 0) return a < Integer.MAX_VALUE / b;
        if (a > 0) return a > Integer.MIN_VALUE / b;
        return b > Integer.MIN_VALUE / a;
    }
}
