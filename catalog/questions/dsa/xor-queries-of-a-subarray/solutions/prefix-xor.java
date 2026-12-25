class Solution {
    public int[] xorQueries(int[] arr, int[][] queries) {
        // prefix[i] is the XOR of the values before position i.
        int[] prefix = new int[arr.length + 1];
        for (int i = 0; i < arr.length; i++) {
            int upToHere = prefix[i] ^ arr[i];
            prefix[i + 1] = upToHere;
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int upToRight = prefix[right + 1];
            int beforeLeft = prefix[left];
            answers[q] = upToRight ^ beforeLeft;
        }
        return answers;
    }
}
