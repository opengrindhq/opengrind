class Solution {
    public int[][] sortTheStudents(int[][] score, int k) {
        int[][] keys = new int[score.length][]; // exam k's score, then whose row it is
        for (int i = 0; i < score.length; i++) {
            keys[i] = new int[] {score[i][k], i};
        }
        Arrays.sort(keys, (a, b) -> Integer.compare(b[0], a[0]));
        int[][] result = new int[score.length][];
        for (int place = 0; place < keys.length; place++) {
            int i = keys[place][1];
            result[place] = score[i]; // the whole row moves
        }
        return result;
    }
}
