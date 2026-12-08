import java.util.Arrays;
import java.util.Comparator;
import java.util.HashSet;
import java.util.Set;

class Solution {
    public int maxPointsInsideSquare(int[][] points, String s) {
        int n = points.length;
        // A square centred at the origin with half-side d holds a point when its larger absolute coordinate is at most d.
        long[] dist = new long[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            dist[i] = Math.max(Math.abs((long) points[i][0]), Math.abs((long) points[i][1]));
            order[i] = i;
        }
        Arrays.sort(order, Comparator.comparingLong(i -> dist[i]));
        Set<Character> taken = new HashSet<>();
        int count = 0;
        int i = 0;
        while (i < n) {
            // Points at the same distance enter the square together.
            int j = i;
            while (j < n && dist[order[j]] == dist[order[i]]) j++;
            Set<Character> inGroup = new HashSet<>();
            for (int t = i; t < j; t++) {
                char tag = s.charAt(order[t]);
                if (taken.contains(tag) || !inGroup.add(tag)) return count;
            }
            taken.addAll(inGroup);
            count += j - i;
            i = j;
        }
        return count;
    }
}
