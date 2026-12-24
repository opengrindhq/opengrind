class Solution {
    public boolean isFibonacci(int n) {
        int term = 0, following = 1;
        while (term < n) {
            int total = term + following;
            term = following;
            following = total;
        }
        return term == n;
    }
}
