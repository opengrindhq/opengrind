class Solution {
    public boolean multiplyOverflows(int a, int b) {
        int top = Integer.MAX_VALUE, low = Integer.MIN_VALUE;
        if (a == 0 || b == 0) return false;
        if (a == -1) return b == low;
        if (b == -1) return a == low;
        int limit;
        boolean outside;
        if (a > 0 && b > 0) {
            limit = top / b;
            outside = a > limit;
        } else if (a < 0 && b < 0) {
            limit = top / b;
            outside = a < limit;
        } else if (a > 0) {
            limit = low / b;
            outside = a > limit;
        } else {
            limit = low / a;
            outside = b > limit;
        }
        return outside;
    }
}
