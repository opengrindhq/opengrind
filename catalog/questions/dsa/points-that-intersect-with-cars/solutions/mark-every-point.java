import java.util.HashSet;
import java.util.Set;

class Solution {
    public int numberOfPoints(int[][] nums) {
        Set<Integer> covered = new HashSet<>();
        for (int[] car : nums) {
            int start = car[0], end = car[1];
            for (int x = start; x <= end; x++) {
                covered.add(x);
            }
        }
        return covered.size();
    }
}
