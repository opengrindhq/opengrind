import java.math.BigInteger;

class Solution {
    public int matrixRank(int[][] matrix) {
        int n = matrix.length, m = matrix[0].length;
        BigInteger[][] rows = new BigInteger[n][m];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < m; c++)
                rows[r][c] = BigInteger.valueOf(matrix[r][c]);
        int rank = 0;
        for (int col = 0; col < m; col++) {
            // The first row not used yet with a nonzero entry in this column, or n when there is none.
            int pivot = rank;
            while (pivot < n && rows[pivot][col].signum() == 0) pivot++;
            if (pivot == n) continue;
            BigInteger[] top = rows[pivot];
            rows[pivot] = rows[rank];
            rows[rank] = top;
            BigInteger head = top[col];
            rank++;
            for (int r = rank; r < n; r++) {
                BigInteger lead = rows[r][col];
                if (lead.signum() == 0) continue;
                // Both products hold head * lead in this column, so the entry becomes 0. No fractions are needed.
                for (int c = 0; c < m; c++)
                    rows[r][c] = head.multiply(rows[r][c]).subtract(lead.multiply(top[c]));
            }
        }
        return rank;
    }
}
