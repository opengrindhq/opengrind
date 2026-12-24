class Solution {
    public int nextGreaterElement(int n) {
        long limit = Integer.MAX_VALUE;
        char[] number = Integer.toString(n).toCharArray();
        if (!stepUp(number)) return -1;
        long result = Long.parseLong(new String(number));  // ten digits can pass the 32-bit limit
        return result <= limit ? (int) result : -1;
    }

    // Turns the digits into their next larger arrangement. False when there is none.
    private boolean stepUp(char[] digits) {
        int last = digits.length - 1;
        int tail = last;  // everything from tail on never rises: its largest order
        int i = tail - 1;
        while (i >= 0 && digits[i] >= digits[tail]) {
            tail = i;
            i--;
        }
        if (i < 0) return false;
        // The tail never rises, so the first larger digit from the right is the smallest larger one.
        int j = last;
        while (digits[j] <= digits[i]) j--;
        swap(digits, i, j);
        for (int lo = tail, hi = last; lo < hi; lo++, hi--) swap(digits, lo, hi);
        return true;
    }

    private void swap(char[] digits, int a, int b) {
        char held = digits[a];
        digits[a] = digits[b];
        digits[b] = held;
    }
}
