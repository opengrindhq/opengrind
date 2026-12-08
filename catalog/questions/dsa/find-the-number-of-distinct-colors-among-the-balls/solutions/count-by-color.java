class Solution {
    public int[] queryResults(int limit, int[][] queries) {
        Map<Integer, Integer> colorOf = new HashMap<>();       // ball -> the color it wears now
        Map<Integer, Integer> ballsWearing = new HashMap<>();  // color -> how many balls wear it now
        int[] result = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int ball = queries[i][0], color = queries[i][1];
            Integer old = colorOf.get(ball);
            if (old != null) {
                int left = ballsWearing.get(old) - 1;
                if (left == 0) {
                    ballsWearing.remove(old);
                } else {
                    ballsWearing.put(old, left);
                }
            }
            colorOf.put(ball, color);
            ballsWearing.merge(color, 1, Integer::sum);
            result[i] = ballsWearing.size();
        }
        return result;
    }
}
