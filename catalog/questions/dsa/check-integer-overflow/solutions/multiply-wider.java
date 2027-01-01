class Solution {
    public boolean multiplyOverflows(int a, int b) {
        long product = (long) a * b;  // Widen first, then multiply.
        return product < Integer.MIN_VALUE || product > Integer.MAX_VALUE;
    }
}
