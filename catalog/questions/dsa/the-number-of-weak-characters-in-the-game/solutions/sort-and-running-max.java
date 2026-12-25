import java.util.Arrays;

class Solution {
    public int numberOfWeakCharacters(int[][] properties) {
        // Attack ascending; for equal attacks, defense descending.
        int[][] ordered = properties.clone();
        Arrays.sort(ordered, (p, q) -> p[0] != q[0] ? Integer.compare(p[0], q[0]) : Integer.compare(q[1], p[1]));
        int weak = 0;
        int bestDefense = 0; // the highest defense among the characters already passed
        for (int i = ordered.length - 1; i >= 0; i--) {
            int defense = ordered[i][1];
            if (defense < bestDefense) weak++;
            bestDefense = Math.max(bestDefense, defense);
        }
        return weak;
    }
}
