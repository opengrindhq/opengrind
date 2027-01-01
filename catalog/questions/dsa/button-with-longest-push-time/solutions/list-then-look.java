import java.util.Arrays;

class Solution {
    public int buttonWithLongestTime(int[][] events) {
        int[] times = new int[events.length];
        times[0] = events[0][1];  // the first press counts from time 0
        for (int i = 1; i < events.length; i++) {
            int previous = events[i - 1][1];
            int time = events[i][1];
            times[i] = time - previous;
        }
        int longest = Arrays.stream(times).max().getAsInt();
        int bestIndex = Integer.MAX_VALUE;
        for (int i = 0; i < events.length; i++) {
            if (times[i] == longest) bestIndex = Math.min(bestIndex, events[i][0]);
        }
        return bestIndex;
    }
}
