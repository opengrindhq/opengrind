class Solution {
    public int smallestUnreachable(int[] arr) {
        long reach = 0;
        for (int a : arr) {
            if (a > reach + 1) break;
            reach += a;
        }
        return (int) (reach + 1);
    }
}
