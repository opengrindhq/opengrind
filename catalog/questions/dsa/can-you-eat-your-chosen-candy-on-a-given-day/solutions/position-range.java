class Solution {
    public boolean[] canEat(int[] candiesCount, int[][] queries) {
        long[] prefix = new long[candiesCount.length + 1]; // prefix[t] is how many candies come before type t
        for (int i = 0; i < candiesCount.length; i++) {
            long before = prefix[i];
            long through = before + candiesCount[i];
            prefix[i + 1] = through;
        }
        boolean[] answer = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int favoriteType = queries[q][0];
            long favoriteDay = queries[q][1], dailyCap = queries[q][2];
            long first = prefix[favoriteType];
            long after = prefix[favoriteType + 1]; // the next type starts here
            long last = after - 1;
            long nearest = favoriteDay; // one candy a day
            long furthest = (favoriteDay + 1) * dailyCap - 1; // the full cap every day
            answer[q] = nearest <= last && first <= furthest;
        }
        return answer;
    }
}
