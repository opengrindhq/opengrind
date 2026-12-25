class Solution {
    public long factorial(int n) {
        if (n == 0) {
            return 1;
        }
        int smaller = n - 1;
        long rest = factorial(smaller);
        long product = n * rest;
        return product;
    }
}
