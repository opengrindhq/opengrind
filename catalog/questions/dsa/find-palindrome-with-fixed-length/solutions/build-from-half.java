class Solution {
    private long mirror(long half, int intLength) {
        String front = Long.toString(half);
        String back = new StringBuilder(front).reverse().toString();
        // An odd length has one middle digit, and front already holds it.
        if (intLength % 2 == 1) back = back.substring(1);
        String whole = front + back;
        return Long.parseLong(whole);
    }

    public long[] kthPalindrome(int[] queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        long count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
        long[] answer = new long[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int k = queries[i];
            if (k > count) {
                answer[i] = -1;
            } else {
                long half = smallestHalf + k - 1;
                long palindrome = mirror(half, intLength);
                answer[i] = palindrome;
            }
        }
        return answer;
    }
}
