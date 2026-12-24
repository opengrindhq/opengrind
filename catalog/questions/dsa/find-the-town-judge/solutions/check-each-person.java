class Solution {
    public int findJudge(int n, int[][] trust) {
        int needed = n - 1; // everybody except the judge
        for (int person = 1; person <= n; person++) {
            boolean trustsSomeone = false;
            for (int[] pair : trust) {
                if (pair[0] == person) {
                    trustsSomeone = true;
                    break;
                }
            }
            if (trustsSomeone) continue;
            int received = 0;
            for (int[] pair : trust) {
                if (pair[1] == person) received++;
            }
            if (received == needed) return person;
        }
        return -1;
    }
}
