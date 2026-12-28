class Solution {
    public int[] findProductsOfElements(long[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            long start = queries[i][0], end = queries[i][1], mod = queries[i][2];
            // Write out the big sequence one number at a time until the end position is reached.
            long product = 1 % mod;
            long position = 0;
            long number = 1;
            while (position <= end) {
                long rest = number; // the part of the number whose powers are still to be written
                while (rest > 0) {
                    long entry = rest & -rest; // its smallest power
                    if (start <= position && position <= end) product = product * entry % mod;
                    position++;
                    rest -= entry;
                }
                number++;
            }
            answer[i] = (int) product;
        }
        return answer;
    }
}
