class Solution {
    public long[] kthPalindrome(int[] queries, int intLength) {
        int halfLen = (intLength + 1) / 2;
        long smallestHalf = 1;
        for (int i = 1; i < halfLen; i++) smallestHalf *= 10;
        long[] answer = new long[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int k = queries[i];
            long found = -1;
            int seen = 0;
            // Walk every palindrome of this length from the smallest, and stop at the k-th.
            for (long half = smallestHalf; half < 10 * smallestHalf; half++) {
                String front = Long.toString(half);
                String back = new StringBuilder(front).reverse().toString();
                // An odd length has one middle digit, and front already holds it.
                if (intLength % 2 == 1) back = back.substring(1);
                String palindrome = front + back;
                seen++;
                if (seen == k) {
                    found = Long.parseLong(palindrome);
                    break;
                }
            }
            answer[i] = found;
        }
        return answer;
    }
}
