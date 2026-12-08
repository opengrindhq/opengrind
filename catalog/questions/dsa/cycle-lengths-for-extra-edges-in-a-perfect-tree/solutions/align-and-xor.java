class Solution {
    public int[] cycleLengthQueries(int n, int[][] queries) {
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1];
            int da = 32 - Integer.numberOfLeadingZeros(a);
            int db = 32 - Integer.numberOfLeadingZeros(b);
            if (da > db) a >>= da - db;
            else if (db > da) b >>= db - da;
            int top = (a == b) ? a : a >> (32 - Integer.numberOfLeadingZeros(a ^ b));
            int dt = 32 - Integer.numberOfLeadingZeros(top);
            out[i] = da + db - 2 * dt + 1;
        }
        return out;
    }
}
