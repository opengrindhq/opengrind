class Solution {
    public char kthCharacter(long k, int[] operations) {
        long index = k - 1;  // zero-based position
        int shifts = 0;
        // Before operation i the word has 2^i letters. A position in the newer half came from the older half,
        // shifted once more when the operation was a 1.
        for (int i = operations.length - 1; i >= 0; i--) {
            if (i >= 62) continue;  // the older half is longer than any index
            long half = 1L << i;
            if (index >= half) {
                index -= half;
                if (operations[i] == 1) shifts++;
            }
        }
        return (char) ('a' + shifts % 26);
    }
}
