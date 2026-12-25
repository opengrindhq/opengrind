class Solution {
    public int numEquivDominoPairs(int[][] dominoes) {
        int total = 0;
        for (int i = 0; i < dominoes.length - 1; i++) {
            for (int j = i + 1; j < dominoes.length; j++) {
                int a = dominoes[i][0], b = dominoes[i][1];
                int c = dominoes[j][0], d = dominoes[j][1];
                boolean as_written = a == c && b == d;
                boolean turned = a == d && b == c;
                boolean matches = as_written || turned;
                if (matches) {
                    total += 1;
                }
            }
        }
        return total;
    }
}
