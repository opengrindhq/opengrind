import java.math.BigInteger;

class Solution {
    public boolean possibleBipartition(int n, int[][] dislikes) {
        // 2000 people make more splits than a long can count.
        BigInteger splits = BigInteger.ONE.shiftLeft(n);
        // Bit i of the mask says which group person i + 1 is in. Try every split.
        for (BigInteger mask = BigInteger.ZERO; mask.compareTo(splits) < 0; mask = mask.add(BigInteger.ONE)) {
            // People are numbered from 1, so place 0 is not used.
            int[] group = new int[n + 1];
            for (int i = 0; i < n; i++) {
                group[i + 1] = mask.testBit(i) ? 1 : 0;
            }
            // The first dislike with both people in one group, if there is one.
            int[] clash = null;
            for (int[] pair : dislikes) {
                if (group[pair[0]] == group[pair[1]]) {
                    clash = pair;
                    break;
                }
            }
            if (clash == null) {
                return true;
            }
        }
        return false;
    }
}
