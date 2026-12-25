class Solution {
    public void sortStack(int[] stack) {
        sortPrefix(stack, stack.length);
    }

    // Sorts the first n values of the array, which play the role of the stack.
    private void sortPrefix(int[] s, int n) {
        if (n == 0) return;
        int top = s[n - 1];
        sortPrefix(s, n - 1);
        insertSorted(s, n - 1, top);
    }

    // Inserts value into the sorted first n values, leaving n + 1 sorted values.
    private void insertSorted(int[] s, int n, int value) {
        boolean fits = n == 0 || s[n - 1] >= value;
        if (fits) {
            s[n] = value;
            return;
        }
        int lifted = s[n - 1];
        insertSorted(s, n - 1, value);
        s[n] = lifted;
    }
}
