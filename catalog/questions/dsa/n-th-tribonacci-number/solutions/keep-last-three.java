class Solution {
    public int tribonacci(int n) {
        int first = 0, second = 1, third = 1;
        for (int i = 0; i < n; i++) {
            int next = first + second + third;
            first = second;
            second = third;
            third = next;
        }
        return first;
    }
}
