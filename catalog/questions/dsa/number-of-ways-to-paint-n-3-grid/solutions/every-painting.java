import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int numOfWays(int n) {
        final int MOD = 1_000_000_007;
        // Every way to paint one row: six rows of two colors, then six rows of three colors.
        String[] rows = {"RYR", "RGR", "YRY", "YGY", "GRG", "GYG", "RYG", "RGY", "YRG", "YGR", "GRY", "GYR"};
        // A painting is a list of places in rows, from the top row down.
        List<int[]> paintings = new ArrayList<>();
        for (int first = 0; first < rows.length; first++) paintings.add(new int[] {first});
        for (int row = 2; row <= n; row++) {
            List<int[]> longer = new ArrayList<>();
            for (int[] painting : paintings) {
                String above = rows[painting[painting.length - 1]];
                for (int place = 0; place < rows.length; place++) {
                    String below = rows[place];
                    if (above.charAt(0) != below.charAt(0) && above.charAt(1) != below.charAt(1)
                            && above.charAt(2) != below.charAt(2)) {
                        int[] next = Arrays.copyOf(painting, painting.length + 1);
                        next[painting.length] = place;
                        longer.add(next);
                    }
                }
            }
            paintings = longer;
        }
        int total = paintings.size() % MOD;
        return total;
    }
}
