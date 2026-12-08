class Solution {
    public int[] xorQueries(int[] arr, int[][] queries) {
        // prefix[i] is the XOR of the values before position i.
        int[] prefix = new int[arr.length + 1];
        for (int i = 0; i < arr.length; i++) {
            prefix[i + 1] = prefix[i] ^ arr[i];
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            answers[q] = prefix[queries[q][1] + 1] ^ prefix[queries[q][0]];
        }
        return answers;
    }
}
