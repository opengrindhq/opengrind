import java.util.Arrays;

class Solution {
    public int numberOfWeakCharacters(int[][] properties) {
        Arrays.sort(properties, (p, q) -> p[0] != q[0] ? Integer.compare(p[0], q[0]) : Integer.compare(q[1], p[1]));
        int weak = 0, bestDefense = 0;
        for (int i = properties.length - 1; i >= 0; i--) {
            int defense = properties[i][1];
            if (defense < bestDefense) weak++;
            bestDefense = Math.max(bestDefense, defense);
        }
        return weak;
    }
}
