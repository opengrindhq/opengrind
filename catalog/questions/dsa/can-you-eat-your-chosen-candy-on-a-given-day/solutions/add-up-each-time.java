class Solution {
    public boolean[] canEat(int[] candiesCount, int[][] queries) {
        boolean[] answer = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int favoriteType = queries[q][0];
            long favoriteDay = queries[q][1], dailyCap = queries[q][2];
            long first = 0;
            for (int i = 0; i < favoriteType; i++) {
                first += candiesCount[i];
            }
            long last = first + candiesCount[favoriteType] - 1;
            long nearest = favoriteDay; // one candy a day
            long furthest = (favoriteDay + 1) * dailyCap - 1; // the full cap every day
            answer[q] = nearest <= last && first <= furthest;
        }
        return answer;
    }
}
