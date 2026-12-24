class Solution {
    public int tribonacci(int n) {
        // third runs two terms past the answer. It can wrap around, but never reaches first, so int is enough.
        int first = 0, second = 1, third = 1;  // terms 0, 1 and 2
        for (int term = 0; term < n; term++) {  // first stands on this term
            int total = first + second + third;
            first = second;
            second = third;
            third = total;
        }
        return first;
    }
}
