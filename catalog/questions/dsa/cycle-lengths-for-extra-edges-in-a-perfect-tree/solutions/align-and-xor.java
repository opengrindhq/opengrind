class Solution {
    public int[] cycleLengthQueries(int n, int[][] queries) {
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1];
            // A label's row in the tree, counted from 1, is its number of bits.
            int da = 32 - Integer.numberOfLeadingZeros(a);
            int db = 32 - Integer.numberOfLeadingZeros(b);
            if (da > db) a >>= da - db;
            else if (db > da) b >>= db - da;
            // How many digits at the end, counting from the first one that differs.
            int differ = a ^ b;
            int split = 32 - Integer.numberOfLeadingZeros(differ);
            int top = a >> split;
            int dt = 32 - Integer.numberOfLeadingZeros(top);
            int length = da + db - 2 * dt + 1;
            out[i] = length;
        }
        return out;
    }
}
