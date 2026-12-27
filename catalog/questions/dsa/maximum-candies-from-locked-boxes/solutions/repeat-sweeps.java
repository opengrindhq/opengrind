import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxCandies(int[] status, int[] candies, int[][] keys, int[][] containedBoxes, int[] initialBoxes) {
        int n = status.length;
        boolean[] hasBox = new boolean[n];
        boolean[] hasKey = new boolean[n];
        boolean[] opened = new boolean[n];
        for (int box : initialBoxes) hasBox[box] = true;
        int total = 0;
        boolean moved = true;
        while (moved) {
            List<Integer> newly = new ArrayList<>(); // the boxes this sweep opens
            for (int box = 0; box < n; box++) {
                if (hasBox[box] && !opened[box] && (status[box] == 1 || hasKey[box])) {
                    opened[box] = true;
                    newly.add(box);
                    total += candies[box];
                    for (int key : keys[box]) hasKey[key] = true;
                    for (int inner : containedBoxes[box]) hasBox[inner] = true;
                }
            }
            moved = !newly.isEmpty(); // a sweep that opens nothing means no later sweep can either
        }
        return total;
    }
}
