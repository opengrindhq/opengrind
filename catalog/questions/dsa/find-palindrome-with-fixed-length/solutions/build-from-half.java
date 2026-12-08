class Solution {
    public long[] kthPalindrome(int[] queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        long count = 9 * smallestHalf;  // one palindrome for each half from smallestHalf up
        long[] answer = new long[queries.length];
        for (int i = 0; i < queries.length; i++) {
            long k = queries[i];
            if (k > count) {
                answer[i] = -1;
                continue;
            }
            String s = Long.toString(smallestHalf + k - 1);
            String reversed = new StringBuilder(s).reverse().toString();
            // For an odd length, skip the middle digit (the last digit of s) when copying the half back.
            String mirrored = s + (intLength % 2 == 1 ? reversed.substring(1) : reversed);
            answer[i] = Long.parseLong(mirrored);
        }
        return answer;
    }
}
